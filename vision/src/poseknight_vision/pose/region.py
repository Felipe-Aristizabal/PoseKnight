"""The part of a picture that a pose model looks at."""

from __future__ import annotations

from dataclasses import dataclass

import cv2
import numpy as np


@dataclass(frozen=True)
class Region:
    """A rectangle on the picture that may be turned and may reach over the edges."""

    centre: np.ndarray  # (2,) pixels
    width: float
    height: float
    angle: float = 0.0  # radians, clockwise on the picture

    @staticmethod
    def whole(image: np.ndarray, aspect: float = 1.0) -> Region:
        """The smallest upright region with ``width / height == aspect`` that contains the whole picture."""
        height, width = image.shape[:2]
        return Region.enclosing(np.array([[0.0, 0.0], [width, height]]), aspect)

    @staticmethod
    def enclosing(points: np.ndarray, aspect: float = 1.0, margin: float = 1.0) -> Region:
        low, high = points.min(axis=0), points.max(axis=0)
        width, height = (high - low) * margin
        return Region((low + high) / 2, max(width, height * aspect), max(height, width / aspect))

    def to_picture(self, points: np.ndarray) -> np.ndarray:
        """Points measured from 0 to 1 inside the region, as pixels of the picture."""
        cos, sin = np.cos(self.angle), np.sin(self.angle)
        across = (points[:, 0] - 0.5) * self.width
        down = (points[:, 1] - 0.5) * self.height
        return self.centre + np.stack([across * cos - down * sin, across * sin + down * cos], axis=1)

    def cut_out(self, image: np.ndarray, width: int, height: int) -> np.ndarray:
        """The region as an upright picture of the given size. Parts outside the picture are black."""
        corners = self.to_picture(np.array([[0.0, 0.0], [1.0, 0.0], [0.0, 1.0]])).astype(np.float32)
        target = np.array([[0, 0], [width, 0], [0, height]], dtype=np.float32)
        matrix = cv2.getAffineTransform(corners, target)
        return cv2.warpAffine(image, matrix, (width, height), flags=cv2.INTER_LINEAR)
