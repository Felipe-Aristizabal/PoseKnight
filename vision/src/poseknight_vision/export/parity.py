"""Examples that prove the game computes the same as the study.

The recognition code exists twice, in Python for training and in C# for playing. This writes movements
together with everything Python makes of them. A test in the game repeats the calculation and compares.

One row per line, a word and its numbers:

    thresholds   the numbers behind the hand-written rules, in the order of their class
    trigger      enter, exit, confirm and rearm
    clip         a new movement starts
    frame        time, then x, y and visibility of the seven joints
    window       time, then the 840 numbers of the motion window that ends there
    rules        the four probabilities of the rules for the window above
    network      the same from the trained network, if there is one
    fired        time and number of every action that starts, with the rules in charge
"""

from __future__ import annotations

from collections.abc import Iterable, Sequence
from dataclasses import astuple
from pathlib import Path

import numpy as np

from poseknight_vision.domain.track import PoseTrack
from poseknight_vision.motion.window import windows_over
from poseknight_vision.recognition.base import Recogniser
from poseknight_vision.recognition.rules import RuleRecogniser, Thresholds
from poseknight_vision.recognition.trigger import TriggerSettings, fire

EVERY = 12  # a window that is compared number by number, in samples


def write_examples(
    path: Path,
    movements: Sequence[PoseTrack],
    thresholds: Thresholds,
    settings: TriggerSettings,
    network: Recogniser | None = None,
) -> None:
    lines: list[str] = []

    def row(word: str, *numbers: Iterable[float]) -> None:
        values = np.concatenate([np.atleast_1d(np.asarray(part, dtype=float)).ravel() for part in numbers])
        lines.append(" ".join([word, *(f"{value:.7g}" for value in values)]))

    row("thresholds", list(astuple(thresholds)))
    row("trigger", list(astuple(settings)))
    rules = RuleRecogniser(thresholds)
    for track in map(_rounded, movements):
        lines.append("clip")
        for time, joints, visibility in zip(track.times, track.joints, track.visibility, strict=True):
            row("frame", [time], np.column_stack([joints, visibility]))
        ends, windows = windows_over(track)
        answers = rules.probabilities(windows)
        guesses = network.probabilities(windows) if network else None
        for sample in range(0, len(ends), EVERY):
            row("window", [ends[sample]], windows[sample])
            row("rules", answers[sample])
            if guesses is not None:
                row("network", guesses[sample])
        for event in fire(ends, answers, settings):
            row("fired", [event.time], [int(event.action)])
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text("\n".join(lines) + "\n", encoding="ascii", newline="\n")


def _rounded(track: PoseTrack, digits: int = 5) -> PoseTrack:
    """Both sides have to start from the same numbers, the ones in the file."""
    return PoseTrack(track.times.round(digits), track.joints.round(digits), track.visibility.round(digits))
