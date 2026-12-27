"""Remembers finished runs, so that a study of many hours survives an interruption."""

from __future__ import annotations

import hashlib
import json
from collections.abc import Callable
from pathlib import Path
from typing import Any

import numpy as np

from poseknight_vision.evaluation.reactions import Reactions


class Notebook:
    """Runs are only remembered for exactly the same ``conditions``: settings, clips and code version."""

    def __init__(self, folder: Path, conditions: Any) -> None:
        text = json.dumps(conditions, sort_keys=True, default=str)
        self._folder = folder / hashlib.sha256(text.encode()).hexdigest()[:12]
        self._folder.mkdir(parents=True, exist_ok=True)
        (self._folder / "conditions.json").write_text(text, encoding="utf-8")

    def once(self, name: str, work: Callable[[], Reactions]) -> Reactions:
        path = self._folder / f"{name}.npz"
        if path.exists():
            with np.load(path) as stored:
                return Reactions(**{key: stored[key] for key in stored.files})
        reactions = work()
        np.savez(
            path,
            truth=reactions.truth,
            first=reactions.first,
            events=reactions.events,
            seconds=reactions.seconds,
        )
        return reactions
