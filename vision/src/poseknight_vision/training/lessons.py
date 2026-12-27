"""The lessons a network can take. A kind of training is one or more of them in a row."""

from __future__ import annotations

import copy
import math
from collections.abc import Callable
from itertools import repeat

import torch
from torch import Tensor, nn
from torch.nn import functional

from poseknight_vision.recognition.network import POSITIONS, MotionNetwork
from poseknight_vision.training.material import RealClips, SyntheticMoments
from poseknight_vision.training.settings import TrainingSettings

JUDGE_EVERY = 4  # epochs
MASK_LENGTH = 5  # samples
MASKED_SHARE = 0.4


def _teacher(
    parameters: list[nn.Parameter], rate: float, decay: float, steps: int
) -> tuple[torch.optim.Optimizer, torch.optim.lr_scheduler.LRScheduler]:
    """AdamW with a short warm-up and a slow fade-out."""
    warm_up = max(1, steps // 20)

    def pace(step: int) -> float:
        if step < warm_up:
            return (step + 1) / warm_up
        return 0.5 * (1 + math.cos(math.pi * (step - warm_up) / max(1, steps - warm_up)))

    optimiser = torch.optim.AdamW(parameters, lr=rate, weight_decay=decay)
    return optimiser, torch.optim.lr_scheduler.LambdaLR(optimiser, pace)


def _step(
    loss: Tensor, optimiser: torch.optim.Optimizer, schedule: torch.optim.lr_scheduler.LRScheduler
) -> None:
    optimiser.zero_grad(set_to_none=True)
    loss.backward()
    optimiser.step()
    schedule.step()


def clip_scores(scores: Tensor, owner: Tensor, clips: int, sharpness: float) -> Tensor:
    """One score per clip and action from the scores of its moments.

    A clip labelled "slash" contains a slash somewhere, nobody noted when. A soft maximum over time lets the
    network find the moment by itself: the clearest moments of a clip decide, and only they are corrected.
    """
    actions = sharpness * scores[:, 1:]
    where = owner.unsqueeze(1).expand_as(actions)
    peak = torch.full((clips, actions.shape[1]), -torch.inf, device=scores.device)
    peak = peak.scatter_reduce(0, where, actions.detach(), "amax")
    total = torch.zeros_like(peak).index_add(0, owner, torch.exp(actions - peak[owner]))
    moments = torch.bincount(owner, minlength=clips).unsqueeze(1)
    pooled = (torch.log(total / moments) + peak) / sharpness
    return torch.cat([torch.zeros_like(pooled[:, :1]), pooled], dim=1)


def learn_moments(
    network: MotionNetwork, moments: SyntheticMoments, settings: TrainingSettings, generator: torch.Generator
) -> None:
    """Name made-up movements, moment by moment."""
    size = 1024
    steps = settings.synthetic_epochs * (len(moments) // size)
    optimiser, schedule = _teacher(
        list(network.parameters()), settings.learning_rate, settings.weight_decay, steps
    )
    network.train()
    for windows, labels in moments.batches(steps, size, generator):
        _step(functional.cross_entropy(network(windows), labels), optimiser, schedule)


def learn_to_fill_gaps(
    network: MotionNetwork, windows: Tensor, settings: TrainingSettings, generator: torch.Generator
) -> None:
    """Guess where hidden body points were. Needs no labels at all, only people who move."""
    guess = nn.Conv1d(network.body.width, POSITIONS, 1).to(windows.device)
    size, joints = 1024, POSITIONS // 2
    steps = settings.masked_epochs * max(1, len(windows) // size)
    parameters = [*network.body.parameters(), *guess.parameters()]
    optimiser, schedule = _teacher(parameters, settings.learning_rate, settings.weight_decay, steps)
    network.train()
    for _ in range(steps):
        original = windows[torch.randint(len(windows), (size,), device=windows.device, generator=generator)]
        blocks = original.shape[-1] // MASK_LENGTH
        hidden = torch.rand(size, joints, blocks, device=windows.device, generator=generator) < MASKED_SHARE
        hidden = hidden.repeat_interleave(MASK_LENGTH, dim=2)
        gap = hidden.repeat_interleave(2, dim=1)
        shown = original.clone()
        shown[:, :POSITIONS][gap] = 0.0
        shown[:, POSITIONS:][hidden] = -1.0
        guessed = guess(network.body(shown))
        _step(
            functional.smooth_l1_loss(guessed[gap], original[:, :POSITIONS][gap], beta=0.1),
            optimiser,
            schedule,
        )


def learn_clips(
    network: MotionNetwork,
    real: RealClips,
    clips: Tensor,
    settings: TrainingSettings,
    generator: torch.Generator,
    judge: Callable[[MotionNetwork], float],
    varied: bool = False,
    also: SyntheticMoments | None = None,
    rate: float | None = None,
) -> None:
    """Learn from labelled clips, if wanted together with made-up movements. Keeps the best-judged state."""
    per_epoch = math.ceil(settings.clips_per_epoch / settings.clips_per_batch)
    steps = settings.epochs * per_epoch
    optimiser, schedule = _teacher(
        list(network.parameters()), rate or settings.learning_rate, settings.weight_decay, steps
    )
    extra = also.batches(steps, 1024, generator) if also else repeat(None)
    best, best_state = -1.0, copy.deepcopy(network.state_dict())
    for epoch in range(1, settings.epochs + 1):
        network.train()
        batches = real.batches(
            clips, settings.clips_per_epoch, settings.clips_per_batch, settings.idle_share, generator
        )
        for batch, made_up in zip(batches, extra, strict=False):
            windows, owner = real.pick(batch, varied, generator)
            scores = clip_scores(network(windows), owner, len(batch), settings.sharpness)
            loss = functional.cross_entropy(scores, real.labels[batch], label_smoothing=0.05)
            if made_up is not None:
                loss = loss + settings.synthetic_weight * functional.cross_entropy(
                    network(made_up[0]), made_up[1]
                )
            _step(loss, optimiser, schedule)
        if epoch % JUDGE_EVERY == 0:
            score = judge(network)
            if score > best:
                best, best_state = score, copy.deepcopy(network.state_dict())
    network.load_state_dict(best_state)
