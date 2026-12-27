"""MoveNet, with the cropping rules from Google's published example."""

from __future__ import annotations

from pathlib import Path

import numpy as np

from poseknight_vision.domain.skeleton import COCO_INDICES
from poseknight_vision.pose.base import PoseReading
from poseknight_vision.pose.region import Region
from poseknight_vision.pose.runtime import Network

VISIBLE = 0.2
SHOULDERS, HIPS = [5, 6], [11, 12]


class MoveNet:
    """Reads one person. The next picture is cropped to where the person was in the last one."""

    def __init__(self, path: Path, device: str = "cpu") -> None:
        self.name = f"MoveNet {path.stem}"
        self._network = Network(path, device)
        self._side = self._network.input_shape[1]
        self._region: Region | None = None

    def reset(self) -> None:
        self._region = None

    def read(self, image: np.ndarray) -> PoseReading | None:
        region = self._region or Region.whole(image)
        square = region.cut_out(image, self._side, self._side)
        output = self._network.run(square[None].astype(self._network.input_type))[0][0, 0]
        points, scores = region.to_picture(output[:, 1::-1].astype(np.float64)), output[:, 2]
        self._region = self._next_region(image, points, scores)
        chosen = list(COCO_INDICES)
        if scores[SHOULDERS].max() < VISIBLE:
            return None
        return PoseReading(joints=points[chosen], confidence=scores[chosen])

    @staticmethod
    def _next_region(image: np.ndarray, points: np.ndarray, scores: np.ndarray) -> Region | None:
        """A square around the hips that is large enough for the whole visible body."""
        if scores[HIPS].max() < VISIBLE or scores[SHOULDERS].max() < VISIBLE:
            return None
        height, width = image.shape[:2]
        centre = points[HIPS].mean(axis=0)
        torso = np.abs(points[SHOULDERS + HIPS] - centre).max()
        body = np.abs(points[scores > VISIBLE] - centre).max()
        half = min(max(1.9 * torso, 1.2 * body), max(*centre, width - centre[0], height - centre[1]))
        return None if half > max(width, height) / 2 else Region(centre, 2 * half, 2 * half)
