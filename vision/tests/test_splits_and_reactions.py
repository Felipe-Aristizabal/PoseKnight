"""The study is only worth something if its splits are clean and its score means what it says."""

import numpy as np
import pytest

from poseknight_vision.data.splits import group_folds, keep_share
from poseknight_vision.data.tracks import Clip
from poseknight_vision.domain.actions import Action
from poseknight_vision.domain.track import PoseTrack
from poseknight_vision.evaluation.reactions import ClipWindows, Reactions, react

STILL = np.array([[0.7, 0.3], [0.8, 0.5], [0.6, 0.5], [0.85, 0.7], [0.55, 0.7], [0.85, 0.9], [0.5, 0.9]])


def clip(number: int, action: Action, group: str = "g", frames: int = 30) -> Clip:
    track = PoseTrack(np.arange(frames) / 30, np.repeat(STILL[None], frames, 0), np.ones((frames, 7)))
    return Clip(f"x/{number}", "x", group, action.name, action, False, 1.0, track)


@pytest.fixture
def clips() -> list[Clip]:
    return [clip(n, Action(n % 4), group=f"person{n % 13}") for n in range(260)]


def test_nobody_is_in_two_parts(clips):
    tested = []
    for split in group_folds(clips):
        people = [{clips[n].group for n in part} for part in (split.train, split.validation, split.test)]
        assert not (people[0] & people[1] or people[0] & people[2] or people[1] & people[2])
        assert len(split.train) + len(split.validation) + len(split.test) == len(clips)
        tested.extend(split.test)
    assert sorted(tested) == list(range(len(clips)))


def test_smaller_training_sets_keep_every_action(clips):
    train = group_folds(clips)[0].train
    small = keep_share(train, clips, 0.1, seed=1)
    assert len(small) < 0.2 * len(train)
    assert {clips[n].action for n in small} == set(Action)
    assert set(small) <= set(train)


def test_scores_of_a_perfect_and_a_silent_game():
    truth = np.array([0, 0, 1, 1, 2, 3])
    ones = np.ones(6)
    perfect = Reactions(truth, truth, (truth > 0).astype(int), ones)
    assert perfect.macro_f1 == 1.0
    assert perfect.false_alarms_per_minute == 0
    silent = Reactions(truth, np.zeros(6, int), np.zeros(6, int), ones)
    assert silent.recall(Action.SLASH) == 0
    assert silent.wrong_action_rate == 0
    assert silent.macro_f1 < 0.2


def test_false_alarms_are_counted_per_minute_of_idle_time():
    reactions = Reactions(
        np.array([0, 0, 1]), np.array([1, 0, 1]), np.array([2, 0, 5]), np.array([15.0, 15.0, 9.0])
    )
    assert reactions.false_alarms_per_minute == pytest.approx(4.0)


def test_reactions_follow_the_right_clip():
    data = ClipWindows([clip(0, Action.IDLE), clip(1, Action.SLASH, frames=45)])
    chosen = np.array([1, 0])
    rows = np.full((len(data.rows(chosen)), 4), 0.05)
    rows[:, 0] = 0.85
    rows[10:20] = [0.05, 0.85, 0.05, 0.05]
    reactions = react(data, chosen, rows)
    assert reactions.first.tolist() == [Action.SLASH, Action.IDLE]
    assert reactions.truth.tolist() == [Action.SLASH, Action.IDLE]
