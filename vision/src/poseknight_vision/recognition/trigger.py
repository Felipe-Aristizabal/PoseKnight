"""From flickering probabilities to clear game events.

The game uses the same rules in C# (``ActionTrigger.cs``). The study measures recognisers through this
trigger, because the player never sees a probability, only whether the knight did what they did.
"""

from __future__ import annotations

from collections.abc import Sequence
from dataclasses import dataclass

import numpy as np

from poseknight_vision.domain.actions import Action


@dataclass(frozen=True)
class TriggerSettings:
    enter: float = 0.6  # probability at which an action may start
    exit: float = 0.4  # probability below which it is over
    confirm: int = 2  # samples in a row that must agree before it starts
    rearm: float = 0.35  # seconds before the same kind of event may start again


@dataclass(frozen=True)
class Fired:
    time: float
    action: Action


class ActionTrigger:
    """Feed it one row of probabilities per sample. It answers with the action that starts now, if any."""

    def __init__(self, settings: TriggerSettings | None = None) -> None:
        self._settings = settings or TriggerSettings()
        self.reset()

    def reset(self) -> None:
        self._active = Action.IDLE
        self._candidate = Action.IDLE
        self._agreeing = 0
        self._last_start = -np.inf

    @property
    def is_blocking(self) -> bool:
        return self._active is Action.BLOCK

    def update(self, time: float, probabilities: Sequence[float] | np.ndarray) -> Action:
        """Returns the action that starts at this sample, or ``IDLE`` when nothing starts."""
        settings = self._settings
        if self._active is not Action.IDLE:
            if probabilities[self._active] >= settings.exit:
                return Action.IDLE
            self._active = Action.IDLE

        likeliest = max(Action, key=probabilities.__getitem__)
        if likeliest is Action.IDLE or probabilities[likeliest] < settings.enter:
            self._candidate, self._agreeing = Action.IDLE, 0
            return Action.IDLE

        self._agreeing = self._agreeing + 1 if likeliest is self._candidate else 1
        self._candidate = likeliest
        if self._agreeing < settings.confirm or time - self._last_start < settings.rearm:
            return Action.IDLE

        self._active, self._last_start = likeliest, time
        self._candidate, self._agreeing = Action.IDLE, 0
        return likeliest


def fire(
    times: np.ndarray, probabilities: np.ndarray, settings: TriggerSettings | None = None
) -> list[Fired]:
    """All events a recogniser would cause during one clip."""
    trigger = ActionTrigger(settings)
    events = []
    for time, row in zip(times.tolist(), probabilities.tolist(), strict=True):
        started = trigger.update(time, row)
        if started is not Action.IDLE:
            events.append(Fired(time, started))
    return events
