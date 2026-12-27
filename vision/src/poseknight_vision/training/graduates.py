"""Finished networks on disk."""

from __future__ import annotations

from dataclasses import asdict
from pathlib import Path

import torch

from poseknight_vision.paths import DATA
from poseknight_vision.recognition.network import MotionNetwork
from poseknight_vision.recognition.trigger import TriggerSettings
from poseknight_vision.training.classroom import Graduate

NETWORKS = DATA / "networks"  # trained on all clips by experiment 8


def save_graduate(graduate: Graduate, path: Path) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    weights = {name: value.cpu() for name, value in graduate.network.state_dict().items()}
    torch.save(
        {
            "body": graduate.network.body_name,
            "weights": weights,
            "trigger": asdict(graduate.trigger),
            "validation_f1": graduate.validation_f1,
        },
        path,
    )


def load_graduate(path: Path) -> Graduate:
    stored = torch.load(path, weights_only=True)
    network = MotionNetwork(stored["body"])
    network.load_state_dict(stored["weights"])
    return Graduate(network, TriggerSettings(**stored["trigger"]), stored["validation_f1"])
