"""Rules and networks answer the same question in the same form, so the game can exchange them."""

import numpy as np
import pytest

from poseknight_vision.domain.actions import ACTION_COUNT, Action
from poseknight_vision.motion.synthetic import make_motion
from poseknight_vision.motion.synthetic.scripts import punch, slash, stay
from poseknight_vision.motion.window import windows_over
from poseknight_vision.recognition.network import BODIES, MotionNetwork, NetworkRecogniser
from poseknight_vision.recognition.rules import RuleRecogniser, Thresholds
from poseknight_vision.recognition.trigger import fire

RECOGNISERS = [RuleRecogniser(), *(NetworkRecogniser(MotionNetwork(body)) for body in BODIES)]


@pytest.mark.parametrize("recogniser", RECOGNISERS, ids=lambda recogniser: recogniser.name)
def test_answers_are_probabilities(recogniser):
    _, windows = windows_over(make_motion(np.random.default_rng(0)).track)
    answer = recogniser.probabilities(windows)
    assert answer.shape == (len(windows), ACTION_COUNT)
    assert answer.dtype == np.float32
    np.testing.assert_allclose(answer.sum(axis=1), 1, atol=1e-5)
    assert answer.min() >= 0


def share_of(reaction: Action, script) -> float:
    rng, hits = np.random.default_rng(3), 0
    for _ in range(40):
        ends, windows = windows_over(make_motion(rng, script).track)
        fired = fire(ends, RuleRecogniser().probabilities(windows))
        hits += (fired[0].action if fired else Action.IDLE) is reaction
    return hits / 40


def test_rules_see_cuts_and_ignore_calm_hands():
    assert share_of(Action.SLASH, slash) > 0.6
    assert share_of(Action.IDLE, stay) > 0.8
    assert share_of(Action.IDLE, punch) > 0.8


def test_random_thresholds_stay_positive_and_differ():
    rng = np.random.default_rng(0)
    first, second = Thresholds.random(rng), Thresholds.random(rng)
    assert first != second
    assert min(vars(first).values()) > 0
