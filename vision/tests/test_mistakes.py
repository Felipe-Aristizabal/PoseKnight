"""The reasons given in the README rest on these counts."""

from pathlib import Path

import numpy as np

from poseknight_vision.data.clips import UTD_MHAD_TITLES, LabelTable, in_plain_words
from poseknight_vision.data.tracks import Clip
from poseknight_vision.domain.actions import Action
from poseknight_vision.domain.track import PoseTrack
from poseknight_vision.evaluation.mistakes import by_class, by_sight, hands_in_sight
from poseknight_vision.evaluation.scoreboard import share_with_interval
from poseknight_vision.paths import CONFIGS


def clip(number: int, action: Action, label: str, seen: float = 1.0) -> Clip:
    """Ten pictures. In the share ``seen`` of them the pose network is sure of both hands."""
    visibility = np.ones((10, 7))
    visibility[round(10 * seen) :, 6] = 0.1
    track = PoseTrack(np.arange(10) / 30, np.zeros((10, 7, 2)), visibility)
    return Clip(f"films/{number}", "films", f"film{number // 2}", label, action, False, 1.0, track)


def test_labels_become_words() -> None:
    assert in_plain_words("a14") == "baseball swing"
    assert in_plain_words("swing_baseball") == "swing baseball"
    assert in_plain_words("BoxingSpeedBag") == "boxing speed bag"


def test_every_numbered_class_has_a_title() -> None:
    assert LabelTable.read(Path(CONFIGS / "labels.toml"), "utd_mhad").actions.keys() <= UTD_MHAD_TITLES.keys()


def test_reactions_are_counted_for_every_class_over_all_repeats() -> None:
    clips = [clip(n, Action.SLASH, "sword") for n in range(4)] + [clip(4, Action.IDLE, "walk")]
    firsts = np.array([[1, 1, 0, 3, 0], [1, 0, 0, 3, 1]])
    sword, walk = by_class(clips, firsts)
    assert sword["right"][0] == 3 / 8
    assert sword["first_reactions"] == [3 / 8, 3 / 8, 0, 2 / 8]
    assert (sword["clips"], sword["people_or_films"]) == (4, 2)
    assert walk["right"][0] == 0.5


def test_a_hand_that_is_not_sure_is_not_in_sight() -> None:
    assert hands_in_sight(clip(0, Action.SLASH, "sword", seen=0.4).track) == 0.4


def test_clips_are_dealt_from_hidden_to_visible_hands() -> None:
    clips = [clip(n, Action.SLASH, "sword", seen) for n, seen in enumerate([1.0, 0.1, 0.9, 0.2, 0.8, 0.0])]
    found_if_seen = np.array([[1, 0, 1, 0, 1, 0]])
    hidden, visible = by_sight(clips, found_if_seen, Action.SLASH, parts=2)
    assert (hidden["right"][0], visible["right"][0]) == (0, 1)
    assert hidden["hands_in_sight"] == [0.0, 0.1, 0.2]


def test_an_interval_knows_that_clips_of_one_film_are_alike() -> None:
    hits = np.repeat([1.0, 0.0], 50)
    _, low, high = share_with_interval(hits, [f"clip{n}" for n in range(100)])
    _, lowest, highest = share_with_interval(hits, [f"film{n // 25}" for n in range(100)])
    assert low < 0.5 < high
    assert highest - lowest > 2 * (high - low)
