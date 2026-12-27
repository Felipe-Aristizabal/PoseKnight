"""The decisions both kinds of recogniser are judged on: the same moments, five times per second."""

from __future__ import annotations

from collections.abc import Sequence
from dataclasses import replace

import numpy as np

from poseknight_vision.data.tracks import Clip
from poseknight_vision.evaluation.reactions import ClipWindows, Reactions, react
from poseknight_vision.motion.window import windows_over
from poseknight_vision.recognition.base import Recogniser
from poseknight_vision.recognition.trigger import TriggerSettings
from poseknight_vision.training.classroom import SENSITIVITIES

STEP = 6  # samples of 30 Hz between two decisions, so five decisions per second
# At this pace a second agreeing decision would cost 0.2 s, so one is enough.
SLOW_SENSITIVITIES = tuple(replace(settings, confirm=1) for settings in SENSITIVITIES)


class Decisions(ClipWindows):
    """The windows of many clips, but only at the moments of decision."""

    def __init__(self, clips: Sequence[Clip]) -> None:
        self.clips = list(clips)
        parts = [windows_over(clip.track, step=STEP) for clip in self.clips]
        self.ends = [ends for ends, _ in parts]
        self.windows = np.concatenate([windows for _, windows in parts])
        self.counts = np.array([len(ends) for ends in self.ends])
        self._first = np.cumsum([0, *self.counts])


def try_sensitivities(
    data: Decisions, clips: np.ndarray, probabilities: np.ndarray
) -> tuple[TriggerSettings, Reactions]:
    """The same free choice of sensitivity as in the other experiments, with one decision to confirm."""
    tried = [(settings, react(data, clips, probabilities, settings)) for settings in SLOW_SENSITIVITIES]
    return max(tried, key=lambda pair: pair[1].macro_f1)


def choose_trigger(data: Decisions, clips: np.ndarray, recogniser: Recogniser) -> TriggerSettings:
    """The sensitivity that suits a recogniser of body points at this pace."""
    return try_sensitivities(data, clips, recogniser.probabilities(data.windows[data.rows(clips)]))[0]
