"""RTMPose, a top-down model: it expects somebody else to say where the person is.

The game knows that there is exactly one player in front of the camera. The first look therefore takes the
whole picture as the person's box, and every later look uses the box around the points found before.
"""

from __future__ import annotations

import zipfile
from pathlib import Path

import numpy as np

from poseknight_vision.domain.skeleton import COCO_INDICES
from poseknight_vision.pose.base import PoseReading
from poseknight_vision.pose.region import Region
from poseknight_vision.pose.runtime import Network

WIDTH, HEIGHT = 192, 256
MEAN = np.array([123.675, 116.28, 103.53], dtype=np.float32)
SPREAD = np.array([58.395, 57.12, 57.375], dtype=np.float32)
VISIBLE = 0.3
BOX_MARGIN = 1.35  # room for the parts of a person that lie outside the outermost body points


class RTMPose:
    """Reads one person. Positions come out as two one-dimensional maps, one across and one down."""

    def __init__(self, path: Path, device: str = "cpu") -> None:
        self.name = f"RTMPose {path.stem}"
        self._network = Network(unpacked(path), device)
        self._region: Region | None = None

    def reset(self) -> None:
        self._region = None

    def read(self, image: np.ndarray) -> PoseReading | None:
        region = self._region or Region.whole(image, WIDTH / HEIGHT)
        picture = (region.cut_out(image, WIDTH, HEIGHT) - MEAN) / SPREAD
        across, down = self._network.run(picture.transpose(2, 0, 1)[None].astype(np.float32))[:2]
        across, down = across[0], down[0]
        places = np.stack([across.argmax(1) / across.shape[1], down.argmax(1) / down.shape[1]], axis=1)
        scores = np.clip(np.minimum(across.max(1), down.max(1)), 0.0, 1.0)
        points, seen = region.to_picture(places), scores > VISIBLE
        self._region = Region.enclosing(points[seen], WIDTH / HEIGHT, BOX_MARGIN) if seen.sum() >= 3 else None
        chosen = list(COCO_INDICES)
        return PoseReading(joints=points[chosen], confidence=scores[chosen]) if seen[chosen].any() else None


def unpacked(archive: Path) -> Path:
    """The authors publish each network inside a zip file, next to settings this study does not need."""
    target = archive.with_suffix(".onnx")
    if not target.exists():
        with zipfile.ZipFile(archive) as files:
            member = next(name for name in files.namelist() if name.endswith(".onnx"))
            target.write_bytes(files.read(member))
    return target
