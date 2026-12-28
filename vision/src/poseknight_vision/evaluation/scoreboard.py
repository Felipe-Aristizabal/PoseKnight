"""Compares recognisers that were tested on the same clips, and says which differences are just luck."""

from __future__ import annotations

from collections.abc import Sequence
from typing import Any

import numpy as np

from poseknight_vision.domain.actions import ACTION_COUNT
from poseknight_vision.evaluation.reactions import Reactions


def gather(parts: Sequence[tuple[np.ndarray, Reactions]]) -> Reactions:
    """The test parts of all folds together, in the order of the clips."""
    order = np.argsort(np.concatenate([clips for clips, _ in parts]))

    def together(name: str) -> np.ndarray:
        return np.concatenate([getattr(reactions, name) for _, reactions in parts])[order]

    return Reactions(together("truth"), together("first"), together("events"), together("seconds"))


def draw_groups(groups: Sequence[str], draws: int = 2000, seed: int = 0) -> tuple[np.ndarray, np.ndarray]:
    """The number of the group each clip belongs to, and how often every group was drawn in every draw."""
    names, member = np.unique(np.array(groups), return_inverse=True)
    chance = np.full(len(names), 1 / len(names))
    return member, np.random.default_rng(seed).multinomial(len(names), chance, size=draws)


def share_with_interval(hits: np.ndarray, groups: Sequence[str]) -> list[float]:
    """The share of hits and its 95 % interval, from drawing whole people and films."""
    member, drawn = draw_groups(groups)
    found, clips = drawn @ np.bincount(member, weights=hits), drawn @ np.bincount(member)
    return [float(hits.mean()), *_interval(found / clips)]


class Scoreboard:
    """One row per recogniser.

    Clips of one person or one film resemble each other, so they are not independent proof. The intervals
    therefore come from drawing whole people and films again and again, the same draw for every recogniser.
    """

    def __init__(self, groups: Sequence[str], draws: int = 2000, seed: int = 0) -> None:
        self._member, self._draws = draw_groups(groups, draws, seed)
        self._drawn: dict[str, np.ndarray] = {}
        self._rows: dict[str, dict[str, Any]] = {}

    def add(self, name: str, title: str, repeats: Sequence[Reactions], **more: Any) -> dict[str, Any]:
        """``repeats`` are the same recogniser trained again from other random starting points."""
        scores = np.array([reactions.macro_f1 for reactions in repeats])
        self._drawn[name] = np.mean([self._score_draws(reactions) for reactions in repeats], axis=0)
        summaries = [reactions.summary() for reactions in repeats]
        self._rows[name] = {
            "title": title,
            **{key: float(np.mean([summary[key] for summary in summaries])) for key in summaries[0]},
            "macro_f1_interval": _interval(self._drawn[name]),
            "macro_f1_repeats": scores.tolist(),
            "confusion": np.sum([reactions.confusion for reactions in repeats], axis=0).tolist(),
            **more,
        }
        return self._rows[name]

    def rows(self) -> dict[str, dict[str, Any]]:
        """All rows. ``lead`` is by how much the best row wins against each one, with its 95 % interval."""
        best = max(self._rows, key=lambda name: self._rows[name]["macro_f1"])
        for name, row in self._rows.items():
            ahead = self._drawn[best] - self._drawn[name]
            row["lead"] = {"of": best, "mean": float(ahead.mean()), "interval": _interval(ahead)}
        return self._rows

    def _score_draws(self, reactions: Reactions) -> np.ndarray:
        """The score of every random draw of people and films."""
        tables = np.zeros((self._draws.shape[1], ACTION_COUNT, ACTION_COUNT))
        np.add.at(tables, (self._member, reactions.truth, reactions.first), 1)
        drawn = np.tensordot(self._draws, tables, axes=1)
        truths, answers = drawn.sum(axis=2), drawn.sum(axis=1)
        f1 = 2 * np.diagonal(drawn, axis1=1, axis2=2) / np.maximum(truths + answers, 1)
        present = truths > 0
        return (f1 * present).sum(axis=1) / present.sum(axis=1)


def _interval(values: np.ndarray) -> list[float]:
    return np.quantile(values, [0.025, 0.975]).tolist()
