"""Turns a trained network into the file the game loads."""

from __future__ import annotations

from pathlib import Path

import numpy as np
import torch
from torch import Tensor, nn

from poseknight_vision.motion.window import CHANNELS, SAMPLES
from poseknight_vision.pose.runtime import Network
from poseknight_vision.recognition.network import MotionNetwork

TOLERANCE = 1e-4


class _WithProbabilities(nn.Module):
    def __init__(self, network: MotionNetwork) -> None:
        super().__init__()
        self._network = network

    def forward(self, motion: Tensor) -> Tensor:
        return self._network(motion).softmax(dim=1)


def write_onnx(network: MotionNetwork, path: Path) -> None:
    """One file without outside data, for one window at a time. Raises if the file answers differently."""
    model = _WithProbabilities(network).cpu().eval()
    example = torch.randn(1, CHANNELS, SAMPLES)
    path.parent.mkdir(parents=True, exist_ok=True)
    torch.onnx.export(
        model,
        (example,),
        str(path),
        dynamo=True,
        opset_version=18,
        input_names=["motion"],
        output_names=["probabilities"],
        external_data=False,
        verbose=False,
    )
    exported, windows = Network(path), torch.randn(20, 1, CHANNELS, SAMPLES)
    with torch.inference_mode():
        for window in windows:
            difference = np.abs(exported.run(window.numpy())[0] - model(window).numpy()).max()
            if difference > TOLERANCE:
                raise RuntimeError(f"the exported network is off by {difference:.2g}")
