"""The person in a made-up recording: sizes, and how an arm bends to reach a point."""

from __future__ import annotations

from dataclasses import dataclass

import numpy as np


@dataclass(frozen=True)
class Body:
    half_width: float
    upper_arm: float
    forearm: float
    nose: np.ndarray

    @staticmethod
    def random(rng: np.random.Generator) -> Body:
        size = rng.uniform(0.88, 1.12)
        return Body(
            half_width=size * rng.uniform(0.16, 0.21),
            upper_arm=size * rng.uniform(0.26, 0.32),
            forearm=size * rng.uniform(0.22, 0.27),
            nose=size * np.array([0.0, rng.uniform(0.21, 0.28), rng.uniform(0.06, 0.12)]),
        )

    @property
    def shoulders(self) -> tuple[np.ndarray, np.ndarray]:
        return np.array([self.half_width, 0.0, 0.0]), np.array([-self.half_width, 0.0, 0.0])


def bend_arm(
    shoulder: np.ndarray, wrist: np.ndarray, elbow_side: np.ndarray, upper: float, lower: float
) -> tuple[np.ndarray, np.ndarray]:
    """Find the elbow for a given hand position. Hands that are out of reach stop at arm's length."""
    towards = wrist - shoulder
    distance = np.linalg.norm(towards, axis=-1, keepdims=True)
    towards = towards / np.maximum(distance, 1e-6)
    distance = np.clip(distance, abs(upper - lower) + 0.06, 0.998 * (upper + lower))
    along = (upper**2 + distance**2 - lower**2) / (2 * distance)
    aside = np.sqrt(np.maximum(upper**2 - along**2, 0.0))
    side = elbow_side - np.sum(elbow_side * towards, axis=-1, keepdims=True) * towards
    side = side / np.maximum(np.linalg.norm(side, axis=-1, keepdims=True), 1e-6)
    return shoulder + along * towards + aside * side, shoulder + distance * towards


def rotate(points: np.ndarray, lean: np.ndarray, turn: np.ndarray, tilt: np.ndarray) -> np.ndarray:
    """Lean forwards (about x), turn (about y) and tilt sideways (about z) the whole upper body."""
    x, y, z = points[..., 0], points[..., 1], points[..., 2]
    cos, sin = np.cos(lean)[:, None], np.sin(lean)[:, None]
    y, z = y * cos - z * sin, y * sin + z * cos
    cos, sin = np.cos(tilt)[:, None], np.sin(tilt)[:, None]
    x, y = x * cos - y * sin, x * sin + y * cos
    cos, sin = np.cos(turn)[:, None], np.sin(turn)[:, None]
    x, z = x * cos + z * sin, -x * sin + z * cos
    return np.stack([x, y, z], axis=-1)
