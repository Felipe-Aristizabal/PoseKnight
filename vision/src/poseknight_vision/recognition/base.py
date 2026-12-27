"""What the game needs from a recogniser, whether somebody wrote its rules or it learned them."""

from __future__ import annotations

from typing import Protocol

import numpy as np


class Recogniser(Protocol):
    name: str

    def probabilities(self, windows: np.ndarray) -> np.ndarray:
        """From motion windows ``(n, 21, 40)`` to one row per window: idle, slash, block, shoot."""
