"""Conclusions of the study rest on these comparisons."""

import numpy as np
import pytest

from poseknight_vision.evaluation.notebook import Notebook
from poseknight_vision.evaluation.reactions import Reactions
from poseknight_vision.evaluation.scoreboard import Scoreboard, gather


def answers(truth: np.ndarray, right: float, seed: int) -> Reactions:
    rng = np.random.default_rng(seed)
    first = np.where(rng.random(len(truth)) < right, truth, rng.integers(0, 4, len(truth)))
    return Reactions(truth, first, (first > 0).astype(int), np.ones(len(truth)))


@pytest.fixture
def truth() -> np.ndarray:
    return np.random.default_rng(0).integers(0, 4, 400)


def test_parts_of_folds_come_back_in_the_order_of_the_clips(truth):
    whole = answers(truth, 0.7, 1)
    clips = np.random.default_rng(2).permutation(400)
    parts = [
        (part, Reactions(whole.truth[part], whole.first[part], whole.events[part], whole.seconds[part]))
        for part in np.array_split(clips, 5)
    ]
    np.testing.assert_array_equal(gather(parts).first, whole.first)


def test_clear_winner_and_draw(truth):
    board = Scoreboard([f"film{n // 5}" for n in range(400)])
    board.add("good", "Good", [answers(truth, 0.9, s) for s in range(3)])
    board.add("bad", "Bad", [answers(truth, 0.4, s) for s in range(3)])
    board.add("twin", "Twin", [answers(truth, 0.9, s) for s in range(10, 13)])
    rows = board.rows()
    low, high = rows["good"]["macro_f1_interval"]
    assert low < rows["good"]["macro_f1"] < high
    assert rows["bad"]["lead"]["interval"][0] > 0.2
    other = "twin" if rows["bad"]["lead"]["of"] == "good" else "good"
    assert rows[other]["lead"]["interval"][0] < 0.02


def test_finished_runs_are_remembered_for_the_same_conditions_only(tmp_path, truth):
    calls = []

    def work() -> Reactions:
        calls.append(1)
        return answers(truth, 0.5, 0)

    first = Notebook(tmp_path, {"epochs": 1}).once("run", work)
    again = Notebook(tmp_path, {"epochs": 1}).once("run", work)
    Notebook(tmp_path, {"epochs": 2}).once("run", work)
    assert len(calls) == 2
    np.testing.assert_array_equal(first.first, again.first)
