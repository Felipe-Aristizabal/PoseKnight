"""Where things are. Heavy files stay outside the repository, in the folder named by ``POSEKNIGHT_DATA``."""

from __future__ import annotations

import json
import os
from pathlib import Path
from typing import Any

PROJECT = Path(__file__).parents[2]
CONFIGS = PROJECT / "configs"
RESULTS = PROJECT / "results"
MODELS = PROJECT / "models"  # the small networks trained here, part of the repository
DATA = Path(os.environ.get("POSEKNIGHT_DATA", Path.home() / "PoseKnightData"))


def write_result(name: str, content: dict[str, Any]) -> Path:
    """Results are plain JSON files under version control. The README quotes nothing that is not in one."""
    RESULTS.mkdir(exist_ok=True)
    path = RESULTS / f"{name}.json"
    path.write_text(json.dumps(content, indent=2, ensure_ascii=False) + "\n", encoding="utf-8", newline="\n")
    print(f"wrote {path.relative_to(PROJECT)}")
    return path


def read_result(name: str) -> dict[str, Any]:
    return json.loads((RESULTS / f"{name}.json").read_text(encoding="utf-8"))
