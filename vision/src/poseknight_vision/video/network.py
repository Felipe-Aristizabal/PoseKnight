"""S3D, a video network that has seen 400 kinds of actions, split into a fixed part and a part that may learn.

The fixed part runs once per decision and its output is stored. Everything trained here reads that output.
"""

from __future__ import annotations

from pathlib import Path

import torch
from torch import Tensor, nn
from torchvision.models.video import S3D_Weights, s3d

from poseknight_vision.domain.actions import ACTION_COUNT

WEIGHTS = "s3d_kinetics400"  # in configs/sources.toml
SPLIT = 14  # features[:14] stay fixed, features[14:] are the last two blocks
STORED = (832, 2, 7, 7)  # what the fixed part says about one decision
POOLED = 1024  # what the last blocks say about it, averaged over place and time
DROPOUT = 0.2  # as in the classifier of S3D


def pretrained(weights: Path | None) -> nn.Module:
    """S3D with the weights in ``weights``, so that nothing is fetched behind the reader's back."""
    network = s3d()
    if weights is not None:
        network.load_state_dict(torch.load(weights, map_location="cpu", weights_only=True))
    return network.eval()


def normalise(pictures: Tensor) -> Tensor:
    """From bytes ``(n, frames, 224, 224, 3)`` to the input of S3D, ``(n, 3, frames, 224, 224)``."""
    preset = S3D_Weights.KINETICS400_V1.transforms()
    mean = torch.tensor(preset.mean, device=pictures.device)
    spread = torch.tensor(preset.std, device=pictures.device)
    return ((pictures.float() / 255 - mean) / spread).permute(0, 4, 1, 2, 3)


class Head(nn.Module):
    """The last two blocks and a new linear layer that names the three actions. Idle always scores zero.

    The blocks keep the statistics of their batch normalisation, so that a clip is judged the same way
    whatever else is in the batch.
    """

    def __init__(self, blocks: nn.Module) -> None:
        super().__init__()
        self.blocks = blocks
        self.pool = nn.AvgPool3d(kernel_size=(2, 7, 7), stride=1)
        self.drop = nn.Dropout(DROPOUT)
        self.linear = nn.Linear(POOLED, ACTION_COUNT - 1)

    def train(self, mode: bool = True) -> Head:
        super().train(mode)
        self.blocks.eval()
        return self

    def describe(self, stored: Tensor) -> Tensor:
        """``(n, 832, 2, 7, 7)`` to ``(n, 1024)``."""
        return self.pool(self.blocks(stored)).flatten(1)

    def name(self, described: Tensor) -> Tensor:
        """Scores of idle, slash, block, shoot."""
        actions = self.linear(self.drop(described))
        return torch.cat([torch.zeros_like(actions[:, :1]), actions], dim=1)

    def forward(self, stored: Tensor) -> Tensor:
        return self.name(self.describe(stored))


def split(network: nn.Module) -> tuple[nn.Module, nn.Module]:
    """The part that is stored and the part that may learn."""
    features = network.get_submodule("features")
    assert isinstance(features, nn.Sequential)
    return features[:SPLIT], features[SPLIT:]
