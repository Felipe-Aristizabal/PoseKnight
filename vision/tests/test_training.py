"""Training must work end to end on a dataset that is so easy that failure means a mistake in the code."""

from pathlib import Path

import numpy as np
import pytest
import torch

from poseknight_vision.data.splits import group_folds
from poseknight_vision.data.tracks import Clip
from poseknight_vision.domain.actions import Action
from poseknight_vision.motion.synthetic import make_motion
from poseknight_vision.motion.synthetic.scripts import block, shoot, slash, stay
from poseknight_vision.recognition.network import BODIES, MotionNetwork
from poseknight_vision.training.classroom import Classroom
from poseknight_vision.training.lessons import clip_scores
from poseknight_vision.training.settings import TrainingPlan

PLAN = TrainingPlan.read(Path(__file__).parents[1] / "configs" / "training.toml")
DEVICE = "cuda" if torch.cuda.is_available() else "cpu"
SCRIPTS = {Action.IDLE: stay, Action.SLASH: slash, Action.BLOCK: block, Action.SHOOT: shoot}


@pytest.fixture(scope="module")
def classroom() -> Classroom:
    rng = np.random.default_rng(0)
    actions = list(Action) * 30
    tracks = [make_motion(rng, SCRIPTS[action]).track for action in actions]
    clips = [
        Clip(f"toy/{n}", "toy", f"person{n // 4 % 12}", action.name, action, False, 1.0, track)
        for n, (action, track) in enumerate(zip(actions, tracks, strict=True))
    ]
    short = {
        "epochs": 4,
        "clips_per_epoch": 192,
        "clips_per_batch": 32,
        "synthetic_recordings": 120,
        "synthetic_epochs": 6,
        "masked_epochs": 1,
    }
    return Classroom(clips, PLAN.settings.model_copy(update=short), DEVICE)


@pytest.mark.parametrize("name", ["synthetic", "mixed", "masked_first"])  # together they use every lesson
def test_training_learns_an_easy_dataset(classroom, name):
    split = group_folds(classroom.data.clips, folds=3)[0]
    graduate = classroom.teach(PLAN.methods[name], split, seed=0)
    assert classroom.test(graduate, split.test).macro_f1 > 0.45


@pytest.mark.parametrize("body", list(BODIES))
def test_networks_never_look_ahead(body):
    network = BODIES[body]().eval()
    windows = torch.randn(2, 21, 40)
    changed = windows.clone()
    changed[:, :, 30:] += 1.0
    torch.testing.assert_close(network(windows)[:, :, :30], network(changed)[:, :, :30], atol=1e-5, rtol=1e-5)


def test_idle_always_scores_zero():
    assert (MotionNetwork()(torch.randn(3, 21, 40))[:, 0] == 0).all()


def test_the_clearest_moment_decides_for_a_clip():
    scores = torch.zeros(20, 4)
    scores[13, Action.BLOCK] = 9.0
    owner = torch.cat([torch.zeros(10, dtype=torch.long), torch.ones(10, dtype=torch.long)])
    pooled = clip_scores(scores, owner, clips=2, sharpness=3.0)
    assert pooled[1].argmax() == Action.BLOCK
    assert pooled[0].abs().max() < 1e-5
