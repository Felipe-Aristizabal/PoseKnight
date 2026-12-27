"""A person's movement over time, and the labelled clip it came from."""

from __future__ import annotations

from dataclasses import dataclass

import numpy as np

from poseknight_vision.domain.actions import Action
from poseknight_vision.domain.skeleton import JOINT_COUNT, MIRROR


@dataclass(frozen=True)
class PoseTrack:
    """Upper-body joints of one person, frame by frame.

    Positions are divided by the image height, so they do not depend on the camera resolution and keep the
    picture's proportions. ``y`` grows downwards.
    """

    times: np.ndarray  # (frames,) seconds, strictly increasing
    joints: np.ndarray  # (frames, 7, 2)
    visibility: np.ndarray  # (frames, 7), 0 to 1

    def __post_init__(self) -> None:
        frames = len(self.times)
        if self.joints.shape != (frames, JOINT_COUNT, 2) or self.visibility.shape != (frames, JOINT_COUNT):
            raise ValueError(
                f"shapes do not match: {self.times.shape}, {self.joints.shape}, {self.visibility.shape}"
            )
        if frames > 1 and not np.all(np.diff(self.times) > 0):
            raise ValueError("times must be strictly increasing")

    @property
    def duration(self) -> float:
        return float(self.times[-1] - self.times[0]) if len(self.times) else 0.0

    def mirrored(self) -> PoseTrack:
        """The same movement in a mirror: a right-handed slash becomes a left-handed one."""
        joints = self.joints[:, MIRROR].copy()
        joints[..., 0] *= -1
        return PoseTrack(self.times, joints, self.visibility[:, MIRROR])


@dataclass(frozen=True)
class Clip:
    """One labelled example.

    ``group`` names the person or the film the clip was cut from. Clips of one group always stay on the same
    side of a train/test split, otherwise the test would reward recognising the person or the scene.
    """

    clip_id: str
    dataset: str
    group: str
    source_label: str
    action: Action
    track: PoseTrack
