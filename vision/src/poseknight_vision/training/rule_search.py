"""Gives the hand-written rules the same chance to learn from the training clips as the networks."""

from __future__ import annotations

import numpy as np

from poseknight_vision.evaluation.reactions import ClipWindows, react
from poseknight_vision.recognition.rules import Measures, RuleRecogniser, Thresholds


def search_thresholds(data: ClipWindows, clips: np.ndarray, tries: int, seed: int) -> Thresholds:
    """Try many random settings and keep the one with which the game would have reacted best."""
    rng = np.random.default_rng(seed)
    seen = Measures.of(data.windows[data.rows(clips)])
    candidates = [Thresholds(), *(Thresholds.random(rng) for _ in range(tries))]

    def score(thresholds: Thresholds) -> float:
        return react(data, clips, RuleRecogniser(thresholds).judge(seen)).macro_f1

    return max(candidates, key=score)
