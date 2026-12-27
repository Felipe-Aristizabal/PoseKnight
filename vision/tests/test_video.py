"""The video pipeline with tiny made-up parts: no weights, no videos."""

import numpy as np
import pytest
import torch
from torch import nn

from poseknight_vision.data.splits import group_folds
from poseknight_vision.data.tracks import Clip
from poseknight_vision.domain.actions import Action
from poseknight_vision.domain.track import PoseTrack
from poseknight_vision.paths import CONFIGS
from poseknight_vision.training.settings import TrainingPlan
from poseknight_vision.video import lessons, store
from poseknight_vision.video.frames import FRAMES, SPAN, frame_numbers, prepare
from poseknight_vision.video.lessons import PixelClassroom
from poseknight_vision.video.moments import SLOW_SENSITIVITIES, Decisions
from poseknight_vision.video.network import POOLED, STORED, Head, normalise

STILL = np.array([[0.7, 0.3], [0.8, 0.5], [0.6, 0.5], [0.85, 0.7], [0.55, 0.7], [0.85, 0.9], [0.5, 0.9]])


def clip(number: int, frames: int = 61) -> Clip:
    track = PoseTrack(np.arange(frames) / 30, np.repeat(STILL[None], frames, 0), np.ones((frames, 7)))
    action = Action(number % 4)
    return Clip(f"x/{number}", "x", f"person{number % 10}", action.name, action, False, 1.0, track)


def test_decisions_come_five_times_per_second():
    decisions = Decisions([clip(0)])
    np.testing.assert_allclose(decisions.ends[0], np.arange(11) / 5)
    assert decisions.windows.shape == (11, 21, 40)
    assert all(settings.confirm == 1 for settings in SLOW_SENSITIVITIES)


def test_the_first_picture_stands_in_for_the_time_before_the_video():
    numbers = frame_numbers(np.array([0.0, 4.0]), rate=30.0)
    assert numbers.shape == (2, FRAMES)
    assert (numbers[0] == 0).all()
    assert numbers[1, -1] == 120
    assert numbers[1, 0] == round((4.0 - SPAN) * 30)


def test_pictures_are_cut_to_the_middle():
    picture = prepare(np.zeros((240, 320, 3), dtype=np.uint8))
    assert picture.shape == (224, 224, 3)
    assert normalise(torch.from_numpy(picture)[None, None]).shape == (1, 3, 1, 224, 224)


def test_idle_always_scores_zero():
    head = Head(nn.Conv3d(STORED[0], POOLED, 1))
    assert (head(torch.randn(2, *STORED))[:, 0] == 0).all()


def test_stored_decisions_are_found_again(tmp_path):
    clips = [clip(1, 31), clip(2, 13)]
    values = np.arange(9, dtype=np.float16).reshape(9, 1, 1, 1, 1)
    np.save(tmp_path / "x.npy", np.broadcast_to(values, (9, *STORED)))
    (tmp_path / "x.json").write_text('{"x/2": [0, 0.2, 0.4], "x/1": [0, 0.2, 0.4, 0.6, 0.8, 1.0]}')
    read = store.Stored(tmp_path, ["x"], clips).read(np.array([0, 5, 6]))
    np.testing.assert_array_equal(read[:, 0, 0, 0, 0], [3, 8, 0])


def test_a_full_disk_stops_before_any_work(tmp_path):
    with pytest.raises(RuntimeError, match="free"):
        store.check_space(tmp_path, 10**12)


class Tiny(nn.Module):
    """Stands in for the last two blocks."""

    def __init__(self) -> None:
        super().__init__()
        self.layer = nn.Conv3d(4, POOLED, 1)

    def forward(self, x: torch.Tensor) -> torch.Tensor:
        return self.layer(x[:, :4])


class Memory:
    """Stands in for the stored outputs: the action of a clip is written into its first channels."""

    def __init__(self, decisions: Decisions) -> None:
        owner = np.repeat(np.arange(len(decisions.clips)), decisions.counts)
        self._action = np.array([int(c.action) for c in decisions.clips])[owner]

    def __len__(self) -> int:
        return len(self._action)

    def read(self, rows: np.ndarray) -> np.ndarray:
        out = np.zeros((len(rows), *STORED), dtype=np.float16)
        out[np.arange(len(rows)), self._action[rows]] = 20.0
        return out


@pytest.mark.parametrize("fine_tuned", [False, True])
def test_training_learns_an_easy_dataset(monkeypatch, fine_tuned):
    monkeypatch.setattr(lessons, "LINEAR_RATE", 0.3)
    decisions = Decisions([clip(number, 13) for number in range(60)])
    plan = TrainingPlan.read(CONFIGS / "training.toml")
    short = {"epochs": 8, "clips_per_epoch": 96, "clips_per_batch": 16, "weight_decay": 0.0}
    settings = plan.settings.model_copy(update=short)
    blocks = Tiny()
    before = blocks.layer.weight.clone()
    room = PixelClassroom(decisions, Memory(decisions), blocks, settings, "cpu")  # ty: ignore[invalid-argument-type]
    split = group_folds(decisions.clips, folds=3)[0]
    graduate = room.teach(split, fine_tuned, seed=0)
    assert room.test(graduate, split.test).macro_f1 > 0.9
    torch.testing.assert_close(blocks.layer.weight, before)  # the given blocks are never changed
