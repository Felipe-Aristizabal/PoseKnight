"""The numbers that belong to the two recognisers, in a file that the game reads when it starts."""

from __future__ import annotations

import json
from dataclasses import asdict
from pathlib import Path

from poseknight_vision.recognition.rules import Thresholds
from poseknight_vision.recognition.trigger import TriggerSettings


def write_calibration(path: Path, trigger: TriggerSettings, rules: Thresholds) -> None:
    content = {"trigger": _in_the_words_of_the_game(trigger), "rules": _in_the_words_of_the_game(rules)}
    path.write_text(json.dumps(content, indent=2) + "\n", encoding="utf-8", newline="\n")


def _in_the_words_of_the_game(numbers: TriggerSettings | Thresholds) -> dict[str, float]:
    return {_camel_case(name): round(value, 6) for name, value in asdict(numbers).items()}


def _camel_case(name: str) -> str:
    first, *others = name.split("_")
    return first + "".join(word.capitalize() for word in others)
