"""Teaches the new part of the video network, with the same loss and the same judge as the motion network."""

from __future__ import annotations

import copy
import math
from dataclasses import dataclass

import numpy as np
import torch
from torch import Tensor, nn
from torch.nn import functional

from poseknight_vision.data.splits import Split
from poseknight_vision.domain.actions import ACTION_COUNT, Action
from poseknight_vision.evaluation.reactions import Reactions, react
from poseknight_vision.recognition.trigger import TriggerSettings
from poseknight_vision.training.lessons import JUDGE_EVERY, clip_scores
from poseknight_vision.training.settings import TrainingSettings
from poseknight_vision.video.moments import Decisions, try_sensitivities
from poseknight_vision.video.network import POOLED, Head
from poseknight_vision.video.store import Stored

LINEAR_RATE = 1e-3
BLOCK_RATE = 1e-4  # gentler, so that what the blocks learned from 400 actions is not lost
MOST_MOMENTS = 24  # of one clip in a training batch: the last 4.8 s, as for the motion network
CHUNK = 192  # decisions that pass the blocks at once


@dataclass(frozen=True)
class PixelGraduate:
    """A trained head, the sensitivity that suited it best on the validation clips, and its score there."""

    head: Head
    fine_tuned: bool
    trigger: TriggerSettings
    validation_f1: float


class PixelClassroom:
    """Trains on some clip numbers and answers for any stored decisions."""

    def __init__(
        self,
        decisions: Decisions,
        stored: Stored,
        blocks: nn.Module,
        settings: TrainingSettings,
        device: str,
    ) -> None:
        self.data = decisions
        self._stored = stored
        self._blocks = blocks.to("cpu")
        self._settings = settings
        self._device = device
        self._labels = torch.tensor([int(clip.action) for clip in decisions.clips])
        self._described: Tensor | None = None

    def teach(self, split: Split, fine_tuned: bool, seed: int) -> PixelGraduate:
        """One complete training. The best state on the validation clips is kept."""
        settings = self._settings
        torch.manual_seed(seed)
        generator = torch.Generator().manual_seed(1000 * split.fold + seed)
        head = Head(copy.deepcopy(self._blocks) if fine_tuned else self._blocks).to(self._device)
        head.requires_grad_(False)
        head.linear.requires_grad_(True)
        groups = [{"params": list(head.linear.parameters()), "lr": LINEAR_RATE}]
        if fine_tuned:
            head.blocks.requires_grad_(True)
            groups.append({"params": list(head.blocks.parameters()), "lr": BLOCK_RATE})
        per_epoch = math.ceil(settings.clips_per_epoch / settings.clips_per_batch)
        optimiser = torch.optim.AdamW(groups, weight_decay=settings.weight_decay)
        schedule = torch.optim.lr_scheduler.LambdaLR(optimiser, _pace(settings.epochs * per_epoch))

        best, best_state, best_trigger = -1.0, copy.deepcopy(head.state_dict()), TriggerSettings(confirm=1)
        for epoch in range(1, settings.epochs + 1):
            head.train()
            for batch in self._batches(split.train, generator):
                optimiser.zero_grad(set_to_none=True)
                # Each clip is scored on its own, so the batch can pass in pieces and the gradients add up
                # to the same. Only a piece at a time needs graphics memory.
                for part in self._pieces(batch) if fine_tuned else [batch]:
                    rows, owner = self._pick(part)
                    scores = head.name(self._describe(head, rows, fine_tuned))
                    pooled = clip_scores(scores, owner.to(self._device), len(part), settings.sharpness)
                    target = self._labels[part].to(self._device)
                    loss = functional.cross_entropy(pooled, target, label_smoothing=0.05, reduction="sum")
                    (loss / len(batch)).backward()
                optimiser.step()
                schedule.step()
            if epoch % JUDGE_EVERY == 0 or epoch == settings.epochs:
                graduate = PixelGraduate(head, fine_tuned, best_trigger, best)
                answers = self.ask(graduate, split.validation)
                trigger, reactions = try_sensitivities(self.data, split.validation, answers)
                if reactions.macro_f1 > best:
                    best, best_trigger = reactions.macro_f1, trigger
                    best_state = copy.deepcopy(head.state_dict())
        head.load_state_dict(best_state)
        return PixelGraduate(head, fine_tuned, best_trigger, best)

    @torch.inference_mode()
    def ask(self, graduate: PixelGraduate, clips: np.ndarray, stored: Stored | None = None) -> np.ndarray:
        """Probabilities for all decisions of ``clips``, one row each.

        With ``stored`` the answer is about other videos (the final test) and ``clips`` are its row numbers.
        """
        head = graduate.head.eval()
        rows = clips if stored is not None else self.data.rows(clips)
        if stored is None and not graduate.fine_tuned:
            described = self._fixed_descriptions(head)[torch.from_numpy(rows)].to(self._device).float()
        else:
            described = self._load(head, stored or self._stored, rows)
        return head.name(described).softmax(dim=1).cpu().numpy()

    def test(self, graduate: PixelGraduate, clips: np.ndarray) -> Reactions:
        return react(self.data, clips, self.ask(graduate, clips), graduate.trigger)

    def _describe(self, head: Head, rows: np.ndarray, fine_tuned: bool) -> Tensor:
        if not fine_tuned:
            return self._fixed_descriptions(head)[torch.from_numpy(rows)].to(self._device).float()
        return self._load(head, self._stored, rows)

    def _load(self, head: Head, stored: Stored, rows: np.ndarray) -> Tensor:
        """Stored decisions through the blocks, always ``CHUNK`` at once.

        The graphics card needs seconds to prepare for every new batch size, so a short rest is filled up
        with repeats and cut off again.
        """
        parts = []
        for start in range(0, len(rows), CHUNK):
            chunk = rows[start : start + CHUNK]
            full = np.resize(chunk, CHUNK)
            read = torch.from_numpy(stored.read(full)).to(self._device).float()
            with torch.autocast(torch.device(self._device).type, torch.bfloat16):
                described = head.describe(read)
            parts.append(described[: len(chunk)].float())
        return torch.cat(parts)

    def _fixed_descriptions(self, head: Head) -> Tensor:
        """When the blocks do not learn, their answer to every decision is worked out only once."""
        if self._described is None:
            described = torch.empty(len(self._stored), POOLED, dtype=torch.float16)
            rows = np.arange(len(self._stored))
            with torch.no_grad():
                for chunk in np.array_split(rows, math.ceil(len(rows) / (20 * CHUNK))):
                    described[torch.from_numpy(chunk)] = self._load(head, self._stored, chunk).half().cpu()
            self._described = described
        return self._described

    def _batches(self, train: np.ndarray, generator: torch.Generator) -> list[np.ndarray]:
        """Random clips in which every action turns up equally often, as ``RealClips.batches`` draws them."""
        settings = self._settings
        clips = torch.from_numpy(train)
        labels = self._labels[clips]
        share = torch.full((ACTION_COUNT,), (1 - settings.idle_share) / (ACTION_COUNT - 1))
        share[Action.IDLE] = settings.idle_share
        chance = (share / torch.bincount(labels, minlength=ACTION_COUNT).clamp(min=1))[labels]
        total = settings.clips_per_epoch
        drawn = clips[torch.multinomial(chance, total, replacement=True, generator=generator)]
        return [part.numpy() for part in drawn.split(settings.clips_per_batch)]

    def _pieces(self, clips: np.ndarray) -> list[np.ndarray]:
        """A batch of clips in pieces whose decisions fit through the blocks at once."""
        sizes = np.minimum(self.data.counts[clips], MOST_MOMENTS)
        pieces, start, total = [], 0, 0
        for number, size in enumerate(sizes):
            if total + size > CHUNK:
                pieces.append(clips[start:number])
                start, total = number, 0
            total += size
        return [*pieces, clips[start:]]

    def _pick(self, clips: np.ndarray) -> tuple[np.ndarray, Tensor]:
        """The decisions of some clips one after another, and for each which clip of the batch it is."""
        parts = [self.data.rows(np.array([clip]))[-MOST_MOMENTS:] for clip in clips]
        owner = torch.repeat_interleave(torch.arange(len(parts)), torch.tensor([len(p) for p in parts]))
        return np.concatenate(parts), owner


def _pace(steps: int):
    """A short warm-up and a slow fade-out, as for the motion network."""
    warm_up = max(1, steps // 20)

    def pace(step: int) -> float:
        if step < warm_up:
            return (step + 1) / warm_up
        return 0.5 * (1 + math.cos(math.pi * (step - warm_up) / max(1, steps - warm_up)))

    return pace
