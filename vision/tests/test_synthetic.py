"""Made-up movements must be possible for a real body, correctly labelled and repeatable."""

import numpy as np
import pytest

from poseknight_vision.domain.actions import Action
from poseknight_vision.motion.synthetic import UNSURE, make_motion
from poseknight_vision.motion.synthetic.body import Body, bend_arm
from poseknight_vision.motion.synthetic.scripts import ACTIONS, OTHERS, block, shoot, slash


def test_same_seed_same_movement():
    first, second = (make_motion(np.random.default_rng(7)) for _ in range(2))
    np.testing.assert_array_equal(first.track.joints, second.track.joints)
    np.testing.assert_array_equal(first.labels, second.labels)


@pytest.mark.parametrize(("script", "action"), [(slash, 1), (block, 2), (shoot, 3)])
def test_actions_are_labelled_with_themselves_only(script, action):
    for seed in range(20):
        labels = make_motion(np.random.default_rng(seed), script).labels
        assert set(labels) == {UNSURE, Action.IDLE, action}


@pytest.mark.parametrize("script", OTHERS)
def test_ordinary_movements_are_idle(script):
    assert set(make_motion(np.random.default_rng(1), script).labels) == {Action.IDLE}


def test_arms_keep_their_length():
    rng = np.random.default_rng(0)
    body = Body.random(rng)
    shoulder, wanted = body.shoulders[0], rng.normal(0, 0.5, (200, 3))
    elbow, wrist = bend_arm(shoulder, wanted, rng.normal(0, 1, (200, 3)), body.upper_arm, body.forearm)
    np.testing.assert_allclose(np.linalg.norm(elbow - shoulder, axis=1), body.upper_arm, atol=1e-6)
    np.testing.assert_allclose(np.linalg.norm(wrist - elbow, axis=1), body.forearm, atol=1e-6)


def test_every_script_can_be_filmed():
    for script in (*ACTIONS, *OTHERS):
        motion = make_motion(np.random.default_rng(2), script)
        assert np.isfinite(motion.track.joints).all()
        assert motion.track.visibility.min() >= 0
        assert motion.track.visibility.max() <= 1
