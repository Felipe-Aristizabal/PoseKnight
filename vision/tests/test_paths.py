"""Result files have to be readable by every JSON parser, not only by Python."""

from __future__ import annotations

import json
import math

import pytest

from poseknight_vision import paths


def test_what_could_not_be_measured_becomes_null(tmp_path, monkeypatch: pytest.MonkeyPatch) -> None:
    monkeypatch.setattr(paths, "METRICS", tmp_path)
    monkeypatch.setattr(paths, "PROJECT", tmp_path)

    paths.write_result("example", {"recall": math.nan, "rows": [1.5, (math.nan, 2)], "title": "Rules"})

    text = (tmp_path / "example.json").read_text(encoding="utf-8")
    assert json.loads(text) == {"recall": None, "rows": [1.5, [None, 2]], "title": "Rules"}
    assert "NaN" not in text
