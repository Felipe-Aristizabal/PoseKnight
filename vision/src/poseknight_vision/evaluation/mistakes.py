"""Which clips a recogniser gets wrong, and what they have in common."""

from __future__ import annotations

from collections.abc import Sequence
from typing import Any

import numpy as np

from poseknight_vision.data.clips import in_plain_words
from poseknight_vision.data.tracks import Clip
from poseknight_vision.domain.actions import ACTION_COUNT, Action
from poseknight_vision.domain.skeleton import Joint
from poseknight_vision.domain.track import PoseTrack
from poseknight_vision.evaluation.scoreboard import share_with_interval

HANDS = [Joint.LEFT_WRIST, Joint.RIGHT_WRIST]
IN_SIGHT = 0.3  # the game trusts a body point from this confidence on


def by_class(clips: Sequence[Clip], firsts: np.ndarray) -> list[dict[str, Any]]:
    """How the game reacted first to every class of the collections.

    ``firsts`` holds the first reaction to every clip, one row per repeat of the training.
    """
    rows = []
    for dataset, label in dict.fromkeys((clip.dataset, clip.source_label) for clip in clips):
        mine = [n for n, clip in enumerate(clips) if (clip.dataset, clip.source_label) == (dataset, label)]
        groups = [clips[n].group for n in mine]
        right = (firsts[:, mine] == clips[mine[0]].action).mean(axis=0)
        reactions = np.bincount(firsts[:, mine].ravel(), minlength=ACTION_COUNT)
        rows.append(
            {
                "collection": dataset,
                "label": label,
                "title": in_plain_words(label),
                "move": clips[mine[0]].action.name.lower(),
                "clips": len(mine),
                "people_or_films": len(set(groups)),
                "right": share_with_interval(right, groups),
                "first_reactions": (reactions / reactions.sum()).tolist(),
            }
        )
    return rows


def hands_in_sight(track: PoseTrack) -> float:
    """The share of the time in which the pose network is sure of both hands."""
    return float((track.visibility[:, HANDS] > IN_SIGHT).all(axis=1).mean())


def by_sight(
    clips: Sequence[Clip], firsts: np.ndarray, action: Action, parts: int = 3
) -> list[dict[str, Any]]:
    """How many of these moves are found, from the clips that hide the hands most to those that show them."""
    mine = np.array([n for n, clip in enumerate(clips) if clip.action == action])
    seen = np.array([hands_in_sight(clips[n].track) for n in mine])
    right = (firsts[:, mine] == action).mean(axis=0)
    rows = []
    for part in np.array_split(np.argsort(seen, kind="stable"), parts):
        groups = [clips[mine[n]].group for n in part]
        rows.append(
            {
                "hands_in_sight": [
                    float(seen[part].min()),
                    float(np.median(seen[part])),
                    float(seen[part].max()),
                ],
                "clips": len(part),
                "right": share_with_interval(right[part], groups),
            }
        )
    return rows
