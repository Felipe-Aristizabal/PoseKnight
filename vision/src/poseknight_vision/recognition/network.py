"""The small networks that learn to recognise movements.

All of them read a motion window and judge its newest moment. They are tiny on purpose: the pose model already
did the seeing, and the game wants an answer thirty times per second next to drawing a world.
"""

from __future__ import annotations

import numpy as np
import torch
from torch import Tensor, nn
from torch.nn import functional

from poseknight_vision.domain.actions import ACTION_COUNT
from poseknight_vision.domain.skeleton import JOINT_COUNT
from poseknight_vision.motion.window import CHANNELS

POSITIONS = 2 * JOINT_COUNT
SPEED_GAIN = 5.0  # brings speeds to about the same size as positions


def with_speeds(windows: Tensor) -> Tensor:
    """Add how far each point moved since the sample before. The first sample stands still."""
    moved = windows[:, :POSITIONS, 1:] - windows[:, :POSITIONS, :-1]
    return torch.cat([windows, functional.pad(moved, (1, 0)) * SPEED_GAIN], dim=1)


class ChannelNorm(nn.Module):
    """Keeps the signal at a steady size, moment by moment.

    Batch statistics would mix real and made-up movements during training, so each moment is scaled by itself.
    """

    def __init__(self, width: int) -> None:
        super().__init__()
        self._gain = nn.Parameter(torch.ones(1, width, 1))

    def forward(self, x: Tensor) -> Tensor:
        return x * self._gain / (x.square().mean(dim=1, keepdim=True) + 1e-5).sqrt()


class CausalBlock(nn.Module):
    """Looks back over ever longer stretches of time, never ahead."""

    def __init__(self, width: int, dilation: int, dropout: float, kernel: int = 3) -> None:
        super().__init__()
        self._history = (kernel - 1) * dilation
        self._look_back = nn.Conv1d(width, width, kernel, dilation=dilation)
        self._mix = nn.Conv1d(width, width, 1)
        self._norm = ChannelNorm(width)
        self._drop = nn.Dropout1d(dropout)  # whole channels, as usual for this kind of network

    def forward(self, x: Tensor) -> Tensor:
        seen = self._look_back(functional.pad(x, (self._history, 0)))
        return x + self._drop(self._mix(functional.gelu(self._norm(seen))))


class TemporalConvolution(nn.Module):
    """The body used for every comparison of training methods. Gives ``(n, width, samples)``."""

    title = "Convolution over time"

    def __init__(self, width: int = 64, dropout: float = 0.15) -> None:
        super().__init__()
        self.width = width
        self._enter = nn.Conv1d(CHANNELS + POSITIONS, width, 1)
        self._blocks = nn.Sequential(*[CausalBlock(width, dilation, dropout) for dilation in (1, 2, 4, 8)])

    def forward(self, windows: Tensor) -> Tensor:
        return self._blocks(self._enter(with_speeds(windows)))


class Recurrent(nn.Module):
    """The same job with a memory that is updated sample by sample."""

    title = "Recurrent (GRU)"

    def __init__(self, width: int = 72, dropout: float = 0.15) -> None:
        super().__init__()
        self.width = width
        self._enter = nn.Linear(CHANNELS + POSITIONS, width)
        self._memory = nn.GRU(width, width, batch_first=True)
        self._drop = nn.Dropout(dropout)

    def forward(self, windows: Tensor) -> Tensor:
        steps = functional.gelu(self._enter(with_speeds(windows).transpose(1, 2)))
        return self._drop(self._memory(steps)[0]).transpose(1, 2)


class Attention(nn.Module):
    """The same job with a small transformer that may look at all past samples at once."""

    title = "Transformer"

    def __init__(self, width: int = 48, layers: int = 2, dropout: float = 0.15, samples: int = 40) -> None:
        super().__init__()
        self.width = width
        self._enter = nn.Linear(CHANNELS + POSITIONS, width)
        self._place = nn.Parameter(torch.randn(1, samples, width) * 0.02)
        layer = nn.TransformerEncoderLayer(
            width, 4, 2 * width, dropout, "gelu", batch_first=True, norm_first=True
        )
        self._layers = nn.TransformerEncoder(layer, layers, enable_nested_tensor=False)
        self.register_buffer(
            "_past_only", nn.Transformer.generate_square_subsequent_mask(samples), persistent=False
        )

    def forward(self, windows: Tensor) -> Tensor:
        steps = self._enter(with_speeds(windows).transpose(1, 2)) + self._place
        return self._layers(steps, mask=self._past_only, is_causal=True).transpose(1, 2)


BODIES = {"tcn": TemporalConvolution, "gru": Recurrent, "transformer": Attention}


class MotionNetwork(nn.Module):
    """A body that understands movement and a head that names it.

    The head scores the three actions. Idle always scores zero, so an action has to earn its place.
    """

    def __init__(self, body: str = "tcn") -> None:
        super().__init__()
        self.body_name = body
        self.body = BODIES[body]()
        self.head = nn.Linear(self.body.width, ACTION_COUNT - 1)

    def forward(self, windows: Tensor) -> Tensor:
        """Scores of the newest moment: idle, slash, block, shoot."""
        actions = self.head(self.body(windows)[:, :, -1])
        return torch.cat([torch.zeros_like(actions[:, :1]), actions], dim=1)

    @property
    def parameter_count(self) -> int:
        return sum(parameter.numel() for parameter in self.parameters())


class NetworkRecogniser:
    """Puts a trained network behind the same interface as the rules."""

    def __init__(self, network: MotionNetwork, name: str = "Trained network") -> None:
        self.name = name
        self._network = network.eval()

    @torch.inference_mode()
    def probabilities(self, windows: np.ndarray) -> np.ndarray:
        device = next(self._network.parameters()).device
        parts = torch.from_numpy(windows).to(device).split(4096)
        return torch.cat([self._network(part).softmax(dim=1) for part in parts]).cpu().numpy()
