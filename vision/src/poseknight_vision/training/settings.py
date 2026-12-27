"""What ``configs/training.toml`` may say. A typing mistake in that file is an error, not a silent default."""

from __future__ import annotations

import tomllib
from pathlib import Path
from typing import Literal

from pydantic import BaseModel, ConfigDict, PositiveFloat, PositiveInt

from poseknight_vision.paths import read_result


class _Strict(BaseModel):
    model_config = ConfigDict(frozen=True, extra="forbid")


class TrainingSettings(_Strict):
    epochs: PositiveInt
    clips_per_epoch: PositiveInt
    clips_per_batch: PositiveInt
    learning_rate: PositiveFloat
    fine_tuning_rate: PositiveFloat
    weight_decay: float
    idle_share: float
    sharpness: PositiveFloat
    synthetic_recordings: PositiveInt
    synthetic_epochs: PositiveInt
    synthetic_weight: PositiveFloat
    masked_epochs: PositiveInt


class Method(_Strict):
    """One kind of training: what the network learns from, and whether something comes first."""

    title: str
    real: bool = False
    varied: bool = False
    synthetic: bool = False
    lesson: Literal["none", "synthetic", "masked"] = "none"


class TrainingPlan(_Strict):
    settings: TrainingSettings
    methods: dict[str, Method]

    @staticmethod
    def read(path: Path) -> TrainingPlan:
        return TrainingPlan.model_validate(tomllib.loads(path.read_text(encoding="utf-8")))

    def winner(self) -> str:
        """The kind of training that did best in experiment 4."""
        scores = read_result("04_training_methods")["recognisers"]
        return max(self.methods, key=lambda name: scores[name]["macro_f1"])
