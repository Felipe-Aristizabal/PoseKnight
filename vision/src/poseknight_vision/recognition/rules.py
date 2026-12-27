"""The recogniser a programmer would write in an afternoon: thresholds on distances and speeds.

It is the baseline every trained network has to beat. Its thresholds are searched on the training clips, so it
gets the same information as the networks. The game carries the same rules in C# (``RuleRecogniser.cs``).
"""

from __future__ import annotations

from dataclasses import dataclass, fields, replace

import numpy as np

from poseknight_vision.domain.actions import ACTION_COUNT, Action
from poseknight_vision.domain.skeleton import JOINT_COUNT, Joint
from poseknight_vision.motion.window import RATE_HZ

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


@dataclass(frozen=True)
class Measures:
    """What the rules look at, one row per window. The thresholds are not needed to measure it."""

    swing_length: np.ndarray  # way of each hand from every earlier moment until now
    swing_speed: np.ndarray
    swing_rise: np.ndarray  # share of that way that goes up
    guard_height: np.ndarray
    guard_width: np.ndarray
    guard_forearm: np.ndarray
    guard_travel: np.ndarray
    bow_reach: np.ndarray  # for each hand as the one that holds the bow
    bow_height: np.ndarray
    chin_distance: np.ndarray

    @staticmethod
    def of(windows: np.ndarray) -> Measures:
        recent = windows[:, : 2 * JOINT_COUNT, -SWING:]
        joints = np.swapaxes(recent, 1, 2).reshape(-1, SWING, JOINT_COUNT, 2)
        path = joints[:, :, LEFT_RIGHT]
        way = path[:, -1:] - path[:, :-1]
        length = np.linalg.norm(way, axis=-1)
        seconds = np.arange(SWING - 1, 0, -1)[None, :, None] / RATE_HZ

        held = joints[:, -HOLD:]
        hands, elbows = held[:, :, LEFT_RIGHT], held[:, :, [Joint.LEFT_ELBOW, Joint.RIGHT_ELBOW]]
        shoulders = held[:, :, [Joint.LEFT_SHOULDER, Joint.RIGHT_SHOULDER]]
        chin = held[:, :, Joint.NOSE] * np.array([1.0, 0.75])
        return Measures(
            swing_length=length,
            swing_speed=length / seconds,
            swing_rise=-way[..., 1] / np.maximum(length, 1e-9),
            guard_height=np.abs(hands[..., 1]).max(axis=(1, 2)),
            guard_width=np.linalg.norm(hands[:, :, 0] - hands[:, :, 1], axis=-1).max(axis=1),
            guard_forearm=(elbows[..., 1] - hands[..., 1]).mean(axis=(1, 2)),
            guard_travel=np.linalg.norm(hands[:, -1] - hands[:, 0], axis=-1).max(axis=1),
            bow_reach=np.linalg.norm(hands - shoulders, axis=-1).min(axis=1),
            bow_height=np.abs(hands[..., 1] - shoulders[..., 1]).max(axis=1),
            chin_distance=np.linalg.norm(hands - chin[:, :, None], axis=-1).max(axis=1)[:, ::-1],
        )


class RuleRecogniser:
    name = "Hand-written rules"

    def __init__(self, thresholds: Thresholds | None = None) -> None:
        self._limits = thresholds or Thresholds()

    def probabilities(self, windows: np.ndarray) -> np.ndarray:
        return self.judge(Measures.of(windows))

    def judge(self, measures: Measures) -> np.ndarray:
        # The rarest pose wins: archers also move fast, and swings pass through the guard.
        choice = np.select(
            [self._shoots(measures), self._slashes(measures), self._blocks(measures)],
            [Action.SHOOT, Action.SLASH, Action.BLOCK],
            Action.IDLE,
        )
        return np.where(np.eye(ACTION_COUNT, dtype=bool)[choice], 0.91, 0.03).astype(np.float32)

    def _slashes(self, seen: Measures) -> np.ndarray:
        """One hand covers a long way in a short time."""
        limits = self._limits
        far, fast = seen.swing_length > limits.swing_length, seen.swing_speed > limits.swing_speed
        return (far & fast & (seen.swing_rise <= limits.swing_rise)).any(axis=(1, 2))

    def _blocks(self, seen: Measures) -> np.ndarray:
        """Both forearms are up in front of the chest, and stay there."""
        limits = self._limits
        high, together = seen.guard_height < limits.guard_height, seen.guard_width < limits.guard_width
        raised, calm = seen.guard_forearm > limits.guard_forearm, seen.guard_travel < limits.guard_travel
        return high & together & raised & calm

    def _shoots(self, seen: Measures) -> np.ndarray:
        """One arm is stretched out at shoulder height while the other hand is at the chin."""
        limits = self._limits
        stretched, level = seen.bow_reach > limits.bow_reach, seen.bow_height < limits.bow_height
        return (stretched & level & (seen.chin_distance < limits.chin_distance)).any(axis=1)
