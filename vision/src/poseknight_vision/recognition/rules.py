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

SWING = 9  # samples: a cut is judged on the last 0.3 seconds
HOLD = 6  # samples: guard and bow are poses, they have to last for 0.2 seconds
LEFT_RIGHT = [Joint.LEFT_WRIST, Joint.RIGHT_WRIST]


@dataclass(frozen=True)
class Thresholds:
    """Lengths are in body scales (about one shoulder width), speeds in body scales per second."""

    swing_speed: float = 5.0  # a hand must be this fast on average
    swing_length: float = 1.3  # get this far from where it was
    swing_rise: float = 0.6  # and not go up much: at most this share of its way
    guard_height: float = 0.45  # both hands this close to the height of the shoulders
    guard_width: float = 0.6  # this close to each other
    guard_forearm: float = 0.25  # and this far above their elbows, on average
    guard_travel: float = 0.35  # and calm: they move no further than this during the hold
    bow_reach: float = 1.1  # one hand this far from its shoulder
    bow_height: float = 0.45  # at about shoulder height
    chin_distance: float = 0.6  # the other hand this close to the chin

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
        joints = np.swapaxes(windows[:, : 2 * JOINT_COUNT], 1, 2).reshape(-1, SAMPLES, JOINT_COUNT, 2)
        # The rarest pose wins: archers also move fast, and swings pass through the guard.
        choice = np.select(
            [self._shoots(joints), self._slashes(joints), self._blocks(joints)],
            [Action.SHOOT, Action.SLASH, Action.BLOCK],
            Action.IDLE,
        )
        return np.where(np.eye(ACTION_COUNT, dtype=bool)[choice], 0.91, 0.03).astype(np.float32)

    def _slashes(self, joints: np.ndarray) -> np.ndarray:
        """One hand covers a long way in a short time."""
        limits = self._limits
        path = joints[:, -SWING:, LEFT_RIGHT]
        way = path[:, -1:] - path[:, :-1]  # from every earlier moment until now
        length = np.linalg.norm(way, axis=-1)
        seconds = np.arange(SWING - 1, 0, -1)[None, :, None] / RATE_HZ
        rises = -way[..., 1] > limits.swing_rise * length
        return ((length > limits.swing_length) & (length / seconds > limits.swing_speed) & ~rises).any(
            axis=(1, 2)
        )

    def _blocks(self, joints: np.ndarray) -> np.ndarray:
        """Both forearms are up in front of the chest, and stay there."""
        limits = self._limits
        held = joints[:, -HOLD:]
        hands, elbows = held[:, :, LEFT_RIGHT], held[:, :, [Joint.LEFT_ELBOW, Joint.RIGHT_ELBOW]]
        high = (np.abs(hands[..., 1]) < limits.guard_height).all(axis=(1, 2))
        together = (np.linalg.norm(hands[:, :, 0] - hands[:, :, 1], axis=-1) < limits.guard_width).all(axis=1)
        raised = (elbows[..., 1] - hands[..., 1]).mean(axis=(1, 2)) > limits.guard_forearm
        calm = (np.linalg.norm(hands[:, -1] - hands[:, 0], axis=-1) < limits.guard_travel).all(axis=1)
        return high & together & raised & calm

    def _shoots(self, joints: np.ndarray) -> np.ndarray:
        """One arm is stretched out at shoulder height while the other hand is at the chin."""
        limits = self._limits
        held = joints[:, -HOLD:]
        hands, shoulders = held[:, :, LEFT_RIGHT], held[:, :, [Joint.LEFT_SHOULDER, Joint.RIGHT_SHOULDER]]
        chin = held[:, :, Joint.NOSE] * np.array([1.0, 0.75])
        stretched = np.linalg.norm(hands - shoulders, axis=-1) > limits.bow_reach
        level = np.abs(hands[..., 1] - shoulders[..., 1]) < limits.bow_height
        at_chin = np.linalg.norm(hands - chin[:, :, None], axis=-1) < limits.chin_distance
        return (stretched & level & at_chin[..., ::-1]).all(axis=1).any(axis=1)
