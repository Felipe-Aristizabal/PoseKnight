"""Where things are. Heavy files stay outside the repository, in the folder named by ``POSEKNIGHT_DATA``."""

from __future__ import annotations

import json
import math
import os
from pathlib import Path
from typing import Any

PROJECT = Path(__file__).parents[2]
CONFIGS = PROJECT / "configs"
METRICS = PROJECT / "reports" / "metrics"  # what the experiments measured
FIGURES = PROJECT / "reports" / "figures"  # charts made from it
MODELS = PROJECT / "models"  # the small networks trained here
DATA = Path(os.environ.get("POSEKNIGHT_DATA", Path.home() / "PoseKnightData"))


def write_result(name: str, content: dict[str, Any]) -> Path:
    """Results are plain JSON files under version control. The README quotes nothing that is not in one."""
    METRICS.mkdir(parents=True, exist_ok=True)
    path = METRICS / f"{name}.json"
    text = json.dumps(_without_nan(content), indent=2, ensure_ascii=False, allow_nan=False)
    path.write_text(text + "\n", encoding="utf-8", newline="\n")
    print(f"wrote {path.relative_to(PROJECT).as_posix()}")
    return path


def read_result(name: str) -> dict[str, Any]:
    return json.loads((METRICS / f"{name}.json").read_text(encoding="utf-8"))


def _without_nan(value: Any) -> Any:
    """What could not be measured becomes ``null``, because JSON has no word for "not a number"."""
    if isinstance(value, dict):
        return {key: _without_nan(entry) for key, entry in value.items()}
    if isinstance(value, list | tuple):
        return [_without_nan(entry) for entry in value]
    return None if isinstance(value, float) and math.isnan(value) else value
