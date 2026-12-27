"""BlazePose, step by step, exactly as the game runs it.

Google's own library hides these steps, but the game has to perform them inside Unity. Writing them once here
lets the study measure the very pipeline the player gets, and compare it with Google's (see
``tests/test_pose_models.py``).

Two networks take turns. The detector looks at the whole picture and finds a person. The landmarker looks at a
turned, square cut-out around that person and places 33 body points. Two extra points say where the person is,
so the next picture can skip the detector.
"""

from __future__ import annotations

from pathlib import Path

import numpy as np

from poseknight_vision.domain.skeleton import BLAZEPOSE_INDICES
from poseknight_vision.pose.base import PoseReading
from poseknight_vision.pose.region import Region
from poseknight_vision.pose.runtime import Network

DETECTOR_SIZE = 224
LANDMARKER_SIZE = 256
DETECTION_THRESHOLD = 0.5
PRESENCE_THRESHOLD = 0.5
REGION_MARGIN = 1.25

# Two points that describe the person rather than a body part: the middle of the hips, and a point on the
# circle that encloses the whole body, straight above the head.
CENTRE_POINT, CIRCLE_POINT = 33, 34


def sigmoid(values: np.ndarray) -> np.ndarray:
    return 1.0 / (1.0 + np.exp(-np.clip(values, -50, 50)))


def region_around(centre: np.ndarray, on_circle: np.ndarray) -> Region:
    """The square that encloses the body circle, turned so that the person stands upright in it."""
    reach = on_circle - centre
    side = 2 * float(np.hypot(*reach)) * REGION_MARGIN
    return Region(centre, side, side, angle=float(np.arctan2(reach[0], -reach[1])))


class BlazePose:
    """Reads one person from a stream of pictures."""

    def __init__(self, folder: Path, variant: str = "full", device: str = "cpu") -> None:
        self.name = f"BlazePose {variant}"
        self._detector = Network(folder / "pose_detection.onnx", device)
        self._landmarker = Network(folder / f"pose_landmarks_detector_{variant}.onnx", device)
        self._anchors = np.loadtxt(folder / "anchors.csv", delimiter=",", dtype=np.float32)[:, :2]
        self._region: Region | None = None

    def reset(self) -> None:
        self._region = None

    def read(self, image: np.ndarray) -> PoseReading | None:
        points = self.read_all(image)
        if points is None:
            return None
        chosen = points[list(BLAZEPOSE_INDICES)]
        return PoseReading(joints=chosen[:, :2], confidence=chosen[:, 2])

    def read_all(self, image: np.ndarray) -> np.ndarray | None:
        """All points as ``(39, 3)``: x and y in pixels, and how visible the point is."""
        points = self._place_points(image, self._region) if self._region else None
        if points is None and (found := self._find_person(image)):
            points = self._place_points(image, found)
        self._region = None if points is None else region_around(*points[[CENTRE_POINT, CIRCLE_POINT], :2])
        return points

    def _find_person(self, image: np.ndarray) -> Region | None:
        whole = Region.whole(image)
        small = whole.cut_out(image, DETECTOR_SIZE, DETECTOR_SIZE).astype(np.float32) / 127.5 - 1.0
        boxes, scores = self._detector.run(small[None])
        best = int(np.argmax(scores[0, :, 0]))
        if sigmoid(scores[0, best, 0]) < DETECTION_THRESHOLD:
            return None
        # Each box lists its middle and size, then four points. The first two are the hips and the circle.
        points = boxes[0, best, 4:8].reshape(2, 2) / DETECTOR_SIZE + self._anchors[best]
        return region_around(*whole.to_picture(points.astype(np.float64)))

    def _place_points(self, image: np.ndarray, region: Region) -> np.ndarray | None:
        square = region.cut_out(image, LANDMARKER_SIZE, LANDMARKER_SIZE).astype(np.float32) / 255.0
        landmarks, presence = self._landmarker.run(square[None])[:2]
        if float(presence.item()) < PRESENCE_THRESHOLD:
            return None
        values = landmarks.reshape(39, 5)  # x, y and depth in cut-out pixels, visibility, presence
        positions = region.to_picture(values[:, :2].astype(np.float64) / LANDMARKER_SIZE)
        return np.concatenate([positions, sigmoid(values[:, 3:4])], axis=1)
