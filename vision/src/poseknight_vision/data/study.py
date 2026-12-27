"""The clips that all training experiments share."""

from __future__ import annotations

from dataclasses import dataclass

from poseknight_vision.data import tracks
from poseknight_vision.data.tracks import Clip
from poseknight_vision.pose.catalogue import CHOSEN

DATASETS = ("utd_mhad", "hmdb51")
FINAL_TEST = "ucf101"  # nobody touches it before experiment 8
FOUND_AT_LEAST = 0.5  # share of a video's frames that show a person


@dataclass(frozen=True)
class Study:
    clips: list[Clip]
    unlabelled: list[Clip]  # people who move, their actions are ignored

    @property
    def groups(self) -> list[str]:
        """Whose clip each one is."""
        return [f"{clip.dataset}/{clip.group}" for clip in self.clips]


def load_study(pose_model: str = CHOSEN) -> Study:
    clips, unlabelled = [], []
    for dataset in DATASETS:
        clips += _usable(tracks.load(tracks.store(pose_model, dataset)))
        path = tracks.store(pose_model, f"{dataset}_unlabelled")
        unlabelled += _usable(tracks.load(path)) if path.exists() else []
    return Study(clips, unlabelled)


def load_final_test(pose_model: str = CHOSEN) -> list[Clip]:
    return _usable(tracks.load(tracks.store(pose_model, FINAL_TEST)))


def _usable(clips: list[Clip]) -> list[Clip]:
    return [clip for clip in clips if clip.found >= FOUND_AT_LEAST]
