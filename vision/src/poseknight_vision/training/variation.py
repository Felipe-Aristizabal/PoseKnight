"""Changes that a movement survives: another camera angle, another body, another arm, a worse webcam."""

from __future__ import annotations

import numpy as np
import torch
from torch import Tensor

from poseknight_vision.domain.skeleton import JOINT_COUNT, MIRROR
from poseknight_vision.domain.track import PoseTrack
from poseknight_vision.motion.window import SAMPLES

HANDS_AND_ELBOWS = slice(3, 7)


def vary_track(track: PoseTrack, rng: np.random.Generator) -> PoseTrack:
    """A little faster or slower, filmed by a camera that skips frames."""
    pace = float(np.clip(np.exp(rng.normal(0, 0.16)), 0.7, 1.4))
    kept = rng.random(len(track.times)) < rng.uniform(0.45, 1.0)
    kept[[0, -1]] = True
    return PoseTrack(track.times[kept] / pace, track.joints[kept], track.visibility[kept])


def vary_windows(windows: Tensor, owner: Tensor, clips: int, generator: torch.Generator) -> Tensor:
    """Change every clip in its own way. ``owner`` says which clip a window belongs to."""
    device = windows.device

    def bell(*shape: int) -> Tensor:
        return torch.randn(shape, device=device, generator=generator)

    def evenly(*shape: int) -> Tensor:
        return torch.rand(shape, device=device, generator=generator)

    count = len(windows)
    points = windows[:, : 2 * JOINT_COUNT].reshape(count, JOINT_COUNT, 2, SAMPLES)
    visibility = windows[:, 2 * JOINT_COUNT :]

    mirrored = (evenly(clips) < 0.5)[owner]
    swapped = list(MIRROR)
    flip = torch.tensor([-1.0, 1.0], device=device).view(1, 1, 2, 1)
    points = torch.where(mirrored.view(-1, 1, 1, 1), points[:, swapped] * flip, points)
    visibility = torch.where(mirrored.view(-1, 1, 1), visibility[:, swapped], visibility)

    angle, stretch = bell(clips) * 0.14, torch.exp(bell(clips, 2) * 0.1)
    turn = torch.stack([angle.cos(), -angle.sin(), angle.sin(), angle.cos()], dim=1).view(-1, 2, 2)
    change = (stretch.unsqueeze(2) * turn)[owner]
    points = torch.einsum("nab,njbs->njas", change, points)
    points = points + (bell(clips, JOINT_COUNT, 2, 1) * 0.04)[owner]
    points = (
        points
        + torch.randn(points.shape, device=device, generator=generator)
        * (evenly(clips, 1, 1, 1) * 0.04)[owner]
    )

    lost = torch.zeros(count, JOINT_COUNT, SAMPLES, device=device)
    begins = evenly(count, 4, 1) * SAMPLES
    moments = torch.arange(SAMPLES, device=device).view(1, 1, -1)
    inside = (moments >= begins) & (moments < begins + 1 + evenly(count, 4, 1) * 6)
    lost[:, HANDS_AND_ELBOWS] = (inside & (evenly(count, 4, 1) < 0.12)).float()
    points = points + (bell(count, JOINT_COUNT, 2, 1) * 0.3) * lost.unsqueeze(2)
    visibility = visibility * (1 - lost * evenly(count, 1, 1)) - evenly(clips, 1, 1)[owner] * 0.1
    return torch.cat([points.reshape(count, -1, SAMPLES), visibility.clamp(0, 1)], dim=1)
