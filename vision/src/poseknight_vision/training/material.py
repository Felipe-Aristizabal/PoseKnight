"""What a network learns from: windows of real clips, and windows of made-up movements."""

from __future__ import annotations

from collections.abc import Iterator, Sequence

import numpy as np
import torch
from torch import Tensor

from poseknight_vision.data.tracks import Clip
from poseknight_vision.domain.actions import ACTION_COUNT, Action
from poseknight_vision.motion.synthetic import UNSURE, make_motion
from poseknight_vision.motion.window import windows_over
from poseknight_vision.training.variation import vary_track, vary_windows

STEP = 3  # training looks at every third moment, which is ten times per second
MOST_WINDOWS = 48  # of one clip


class RealClips:
    """Labelled video clips. Their label says what happened, but not when.

    The first version of every clip is the original. The others are a little faster or slower and miss some
    frames. They are made once, because that is the only slow part of the variation.
    """

    def __init__(self, clips: Sequence[Clip], versions: int, seed: int, device: str) -> None:
        rng = np.random.default_rng(seed)
        parts, counts = [], []
        for version in range(versions):
            for clip in clips:
                track = vary_track(clip.track, rng) if version else clip.track
                _, windows = windows_over(track, step=STEP)
                windows = windows[-MOST_WINDOWS:]
                parts.append(windows)
                counts.append(len(windows))
        self.windows = torch.from_numpy(np.concatenate(parts)).to(device)
        self.labels = torch.tensor([int(clip.action) for clip in clips], device=device)
        self._counts = torch.tensor(counts, device=device).view(versions, len(clips))
        self._firsts = (torch.tensor(np.cumsum([0, *counts])[:-1], device=device)).view(versions, len(clips))

    def pick(self, clips: Tensor, varied: bool, generator: torch.Generator) -> tuple[Tensor, Tensor]:
        """The windows of some clips one after another, and for each window which clip it belongs to."""
        device = self.windows.device
        versions = len(self._counts) if varied else 1
        version = torch.randint(versions, (len(clips),), device=device, generator=generator)
        counts, firsts = self._counts[version, clips], self._firsts[version, clips]
        owner = torch.repeat_interleave(torch.arange(len(clips), device=device), counts)
        before = torch.cumsum(counts, 0) - counts
        rows = torch.arange(len(owner), device=device) - before[owner] + firsts[owner]
        windows = self.windows[rows]
        return (vary_windows(windows, owner, len(clips), generator) if varied else windows), owner

    def batches(
        self, clips: Tensor, total: int, size: int, idle_share: float, generator: torch.Generator
    ) -> Iterator[Tensor]:
        """Random clips in which every action turns up equally often, however rare it is in the data."""
        labels = self.labels[clips]
        share = torch.full((ACTION_COUNT,), (1 - idle_share) / (ACTION_COUNT - 1), device=clips.device)
        share[Action.IDLE] = idle_share
        chance = (share / torch.bincount(labels, minlength=ACTION_COUNT).clamp(min=1))[labels]
        drawn = clips[torch.multinomial(chance, total, replacement=True, generator=generator)]
        yield from drawn.split(size)


class SyntheticMoments:
    """Moments of made-up movements. Here every single window has its own exact label."""

    def __init__(self, recordings: int, seed: int, device: str) -> None:
        rng = np.random.default_rng(seed)
        parts, labels = [], []
        for _ in range(recordings):
            motion = make_motion(rng)
            ends, windows = windows_over(motion.track, step=STEP)
            label = motion.label_at(ends)
            parts.append(windows[label != UNSURE])
            labels.append(label[label != UNSURE])
        self.windows = torch.from_numpy(np.concatenate(parts)).to(device)
        self.labels = torch.from_numpy(np.concatenate(labels)).to(device)
        share = 1 / torch.bincount(self.labels, minlength=ACTION_COUNT).double().sqrt()
        self._chance = share[self.labels]

    def __len__(self) -> int:
        return len(self.labels)

    def batches(self, batches: int, size: int, generator: torch.Generator) -> Iterator[tuple[Tensor, Tensor]]:
        order = torch.multinomial(self._chance.float(), batches * size, replacement=True, generator=generator)
        for rows in order.split(size):
            yield self.windows[rows], self.labels[rows]
