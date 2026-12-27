"""How close found joints are to the ones people marked by hand."""

from __future__ import annotations

import numpy as np

from poseknight_vision.domain.skeleton import COCO_INDICES

# How much people themselves disagree about each joint, from the COCO evaluation rules.
_COCO_SPREAD = np.array(
    [
        0.026,
        0.025,
        0.025,
        0.035,
        0.035,
        0.079,
        0.079,
        0.072,
        0.072,
        0.062,
        0.062,
        0.107,
        0.107,
        0.087,
        0.087,
        0.089,
        0.089,
    ]
)
SPREAD = _COCO_SPREAD[list(COCO_INDICES)]


def joint_similarity(found: np.ndarray | None, marked: np.ndarray, area: float) -> np.ndarray:
    """COCO's similarity per joint: 1 is a perfect hit, 0 is far off. Nobody found counts as 0."""
    if found is None:
        return np.zeros(len(marked))
    distance = np.sum((found - marked) ** 2, axis=-1)
    return np.exp(-distance / (2 * area * (2 * SPREAD) ** 2))


def mean_with_interval(values: np.ndarray, rounds: int = 2000, seed: int = 0) -> tuple[float, float, float]:
    """The mean and its 95 % interval, found by drawing the pictures again and again."""
    rng = np.random.default_rng(seed)
    means = values[rng.integers(len(values), size=(rounds, len(values)))].mean(axis=1)
    low, high = np.quantile(means, [0.025, 0.975])
    return float(values.mean()), float(low), float(high)
