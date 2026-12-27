"""What the study needs from a pose model, whichever one it is."""

from __future__ import annotations

from dataclasses import dataclass
from typing import Protocol

import numpy as np


@dataclass(frozen=True)
class PoseReading:
    """The seven upper-body joints of one person in one picture."""

    joints: np.ndarray  # (7, 2) pixels in the picture that was given
    confidence: np.ndarray  # (7,), 0 to 1


class PoseModel(Protocol):
    """One interface for every pose model, so that experiments never mention a specific one."""

    name: str

    def reset(self) -> None:
        """Forget the previous picture. Call it before a new clip or an unrelated picture."""

    def read(self, image: np.ndarray) -> PoseReading | None:
        """Find the person in an RGB picture, or return None when nobody is visible."""
