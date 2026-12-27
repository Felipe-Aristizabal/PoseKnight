"""The recogniser a programmer would write in an afternoon: thresholds on distances and speeds.

It is the baseline every trained network has to beat. Its thresholds are searched on the training clips, so it
gets the same information as the networks. The game carries the same rules in C# (``RuleRecogniser.cs``).
"""

from __future__ import annotations

from dataclasses import dataclass, fields, replace

import numpy as np

from poseknight_vision.domain.actions import ACTION_COUNT, Action
from poseknight_vision.domain.skeleton import JOINT_COUNT, Joint
from poseknight_vision.motion.window import RATE_HZ, SAMPLES

SWING_SAMPLES = 8  # a cut is judged on the last quarter of a second


@dataclass(frozen=True)
class Thresholds:
    """Lengths are in body scales (about one shoulder width), speeds in body scales per second."""

    swing_speed: float = 5.0  # a hand must reach this speed
    swing_length: float = 0.8  # and get this far from where it was
    guard_height: float = 0.55  # both hands this close to the height of the shoulders
    guard_width: float = 0.75  # and this close to each other
    guard_speed: float = 4.0  # and calmer than this
    bow_reach: float = 0.95  # one hand this far from its shoulder
    bow_height: float = 0.5  # at about shoulder height
    chin_distance: float = 0.75  # the other hand this close to the face

    @staticmethod
    def random(rng: np.random.Generator) -> Thresholds:
        """A guess somewhere around the values above, for the search on the training clips."""
        base = Thresholds()
        return replace(
            base, **{f.name: getattr(base, f.name) * float(np.exp(rng.normal(0, 0.35))) for f in fields(base)}
        )


class RuleRecogniser:
    name = "Hand-written rules"

    def __init__(self, thresholds: Thresholds | None = None) -> None:
        self._limits = thresholds or Thresholds()

    def probabilities(self, windows: np.ndarray) -> np.ndarray:
        limits = self._limits
        joints = np.swapaxes(windows[:, : 2 * JOINT_COUNT], 1, 2).reshape(-1, SAMPLES, JOINT_COUNT, 2)
        hands = joints[:, :, [Joint.LEFT_WRIST, Joint.RIGHT_WRIST]]
        shoulders = joints[:, -1, [Joint.LEFT_SHOULDER, Joint.RIGHT_SHOULDER]]
        now, nose = hands[:, -1], joints[:, -1, Joint.NOSE]

        # Speed over two samples, because a single one mostly measures how much the points tremble.
        speeds = np.linalg.norm(hands[:, 2:] - hands[:, :-2], axis=-1) * RATE_HZ / 2
        speed = speeds[:, -SWING_SAMPLES:].max(axis=1)
        way = np.linalg.norm(now - hands[:, -SWING_SAMPLES], axis=-1)
        slash = ((speed > limits.swing_speed) & (way > limits.swing_length)).any(axis=1)

        apart = np.linalg.norm(now[:, 0] - now[:, 1], axis=-1)
        block = (
            (np.abs(now[..., 1]) < limits.guard_height).all(axis=1)
            & (apart < limits.guard_width)
            & (speeds[:, -1] < limits.guard_speed).all(axis=1)
        )

        reach = np.linalg.norm(now - shoulders, axis=-1)
        level = np.abs(now[..., 1] - shoulders[..., 1]) < limits.bow_height
        at_chin = np.linalg.norm(now - nose[:, None], axis=-1) < limits.chin_distance
        shoot = ((reach > limits.bow_reach) & level & at_chin[:, ::-1]).any(axis=1)

        # The rarest pose wins: archers also move fast, and swings pass through the guard.
        choice = np.select([shoot, slash, block], [Action.SHOOT, Action.SLASH, Action.BLOCK], Action.IDLE)
        return np.where(np.eye(ACTION_COUNT, dtype=bool)[choice], 0.91, 0.03).astype(np.float32)
