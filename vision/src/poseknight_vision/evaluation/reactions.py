"""How the game would have reacted to recorded people.

Accuracy per frame says little about a game. A player notices three things: my move was ignored, the knight
did something else, or the knight did something although I did nothing. Those are the numbers measured here.
"""

from __future__ import annotations

from collections.abc import Sequence
from dataclasses import dataclass

import numpy as np

from poseknight_vision.data.tracks import Clip
from poseknight_vision.domain.actions import ACTION_COUNT, Action
from poseknight_vision.motion.window import windows_over
from poseknight_vision.recognition.base import Recogniser
from poseknight_vision.recognition.trigger import TriggerSettings, fire


class ClipWindows:
    """All windows of many clips, exactly as the game would see them, computed once and used by every test."""

    def __init__(self, clips: Sequence[Clip]) -> None:
        self.clips = list(clips)
        parts = [windows_over(clip.track) for clip in self.clips]
        self.ends = [ends for ends, _ in parts]
        self.windows = np.concatenate([windows for _, windows in parts])
        self._first = np.cumsum([0, *(len(ends) for ends in self.ends)])

    def rows_of(self, clip: int) -> slice:
        return slice(self._first[clip], self._first[clip + 1])

    def rows(self, clips: np.ndarray) -> np.ndarray:
        return np.concatenate([np.arange(self._first[clip], self._first[clip + 1]) for clip in clips])


@dataclass(frozen=True)
class Reactions:
    """One entry per clip."""

    truth: np.ndarray
    first: np.ndarray  # the first action the game would have performed, idle if none
    events: np.ndarray  # how many actions it would have performed
    seconds: np.ndarray

    @property
    def confusion(self) -> np.ndarray:
        """Rows: what the person did. Columns: how the game reacted first."""
        table = np.zeros((ACTION_COUNT, ACTION_COUNT), dtype=int)
        np.add.at(table, (self.truth, self.first), 1)
        return table

    @property
    def macro_f1(self) -> float:
        """The balance of missed and wrong reactions, where every action counts the same, however rare."""
        table = self.confusion
        present = table.sum(axis=1) > 0
        hits = np.diag(table)
        f1 = 2 * hits / np.maximum(table.sum(axis=0) + table.sum(axis=1), 1)
        return float(f1[present].mean())

    def recall(self, action: Action) -> float:
        """How often the game did what the person did."""
        mine = self.truth == action
        return float((self.first[mine] == action).mean()) if mine.any() else float("nan")

    @property
    def wrong_action_rate(self) -> float:
        """How often a real move led to a different move."""
        moved = self.truth != Action.IDLE
        return float(((self.first != self.truth) & (self.first != Action.IDLE))[moved].mean())

    @property
    def false_alarms_per_minute(self) -> float:
        """How often the knight moved by itself while people did ordinary things."""
        idle = self.truth == Action.IDLE
        return float(self.events[idle].sum() / (self.seconds[idle].sum() / 60))

    def summary(self) -> dict[str, float]:
        return {
            "macro_f1": self.macro_f1,
            **{f"recall_{action.name.lower()}": self.recall(action) for action in Action if action},
            "wrong_action_rate": self.wrong_action_rate,
            "false_alarms_per_minute": self.false_alarms_per_minute,
        }


def react(
    data: ClipWindows, chosen: np.ndarray, probabilities: np.ndarray, settings: TriggerSettings | None = None
) -> Reactions:
    """Run the trigger over the ``chosen`` clips. ``probabilities`` holds their rows one after another."""
    first, events, start = [], [], 0
    for clip in chosen:
        ends = data.ends[clip]
        fired = fire(ends, probabilities[start : start + len(ends)], settings)
        first.append(fired[0].action if fired else Action.IDLE)
        events.append(len(fired))
        start += len(ends)
    return Reactions(
        truth=np.array([data.clips[clip].action for clip in chosen], dtype=int),
        first=np.array(first, dtype=int),
        events=np.array(events),
        seconds=np.array([data.clips[clip].track.duration for clip in chosen]),
    )


def try_recogniser(
    recogniser: Recogniser, data: ClipWindows, chosen: np.ndarray, settings: TriggerSettings | None = None
) -> Reactions:
    return react(data, chosen, recogniser.probabilities(data.windows[data.rows(chosen)]), settings)
