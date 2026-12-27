"""Splits in which nobody from the training clips turns up in the test."""

from __future__ import annotations

from collections.abc import Sequence
from dataclasses import dataclass

import numpy as np
from sklearn.model_selection import StratifiedGroupKFold

from poseknight_vision.data.tracks import Clip


@dataclass(frozen=True)
class Split:
    """Clip numbers. Choices are made on ``validation``. ``test`` is only looked at once per network."""

    fold: int
    train: np.ndarray
    validation: np.ndarray
    test: np.ndarray


def group_folds(clips: Sequence[Clip], folds: int = 5, seed: int = 0) -> list[Split]:
    """Every clip is in the test part exactly once. The next fold serves as validation."""
    groups = [f"{clip.dataset}/{clip.group}" for clip in clips]
    kinds = [f"{clip.dataset}/{clip.action.name}" for clip in clips]
    dealer = StratifiedGroupKFold(folds, shuffle=True, random_state=seed)
    parts = [part for _, part in dealer.split(np.zeros(len(clips)), kinds, groups)]
    everything = np.arange(len(clips))
    return [
        Split(
            fold=fold,
            train=np.setdiff1d(everything, np.concatenate([parts[fold], parts[(fold + 1) % folds]])),
            validation=parts[(fold + 1) % folds],
            test=parts[fold],
        )
        for fold in range(folds)
    ]


def keep_share(train: np.ndarray, clips: Sequence[Clip], share: float, seed: int) -> np.ndarray:
    """A smaller training set with the same mix of actions, to see how much data is needed."""
    if share >= 1:
        return train
    rng = np.random.default_rng(seed)
    kinds = np.array([f"{clips[index].dataset}/{clips[index].action.name}" for index in train])
    kept = []
    for kind in np.unique(kinds):
        members = rng.permutation(train[kinds == kind])
        kept.append(members[: max(2, round(share * len(members)))])
    return np.sort(np.concatenate(kept))
