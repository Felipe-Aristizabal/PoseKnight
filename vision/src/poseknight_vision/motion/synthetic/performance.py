"""From a script to a body that moves smoothly through the room."""

from __future__ import annotations

from dataclasses import dataclass

import numpy as np

from poseknight_vision.domain.actions import Action
from poseknight_vision.domain.skeleton import JOINT_COUNT, Joint
from poseknight_vision.motion.synthetic.body import Body, bend_arm, rotate
from poseknight_vision.motion.synthetic.scripts import Move

RATE_HZ = 60.0


UNSURE = -1  # label of moments that belong to an action but cannot be recognised yet


@dataclass(frozen=True)
class Performance:
    """The body in the room at every 1/60 s."""

    joints: np.ndarray  # (steps, 7, 3)
    labels: np.ndarray  # (steps,)


def perform(moves: list[Move], body: Body, rng: np.random.Generator) -> Performance:
    start = moves[0]
    columns = [np.concatenate([start.left, start.right, *start.elbows, [start.turn]])]
    labels = [np.zeros(1, dtype=int)]
    for move in moves:
        steps = max(2, round(move.seconds * RATE_HZ))
        share = np.arange(1, steps + 1) / steps
        goal = np.concatenate([move.left, move.right, *move.elbows, [move.turn]])
        path = (
            columns[-1][-1] + (goal - columns[-1][-1]) * smooth_step(share)[:, None]
            if len(columns) > 1
            else (columns[0] + (goal - columns[0]) * smooth_step(share)[:, None])
        )
        path[:, [2, 5]] += move.arc * np.sin(np.pi * smooth_step(share))[:, None]
        columns.append(path)
        label = np.full(steps, int(move.action))
        if move.action is not Action.IDLE:
            label[share < move.action_from] = UNSURE
            label[share < move.unsure_from] = Action.IDLE
        labels.append(label)
    columns[0] = columns[0][None]
    state = soften(np.concatenate(columns), rng.uniform(0.015, 0.04))

    left_shoulder, right_shoulder = body.shoulders
    left_elbow, left_wrist = bend_arm(
        left_shoulder, state[:, 0:3], state[:, 6:9], body.upper_arm, body.forearm
    )
    right_elbow, right_wrist = bend_arm(
        right_shoulder, state[:, 3:6], state[:, 9:12], body.upper_arm, body.forearm
    )
    steps = len(state)
    joints = np.empty((steps, JOINT_COUNT, 3))
    joints[:, Joint.NOSE] = body.nose + drift(rng, steps, 3, seconds=0.6) * 0.012
    joints[:, Joint.LEFT_SHOULDER], joints[:, Joint.RIGHT_SHOULDER] = left_shoulder, right_shoulder
    joints[:, Joint.LEFT_ELBOW], joints[:, Joint.RIGHT_ELBOW] = left_elbow, right_elbow
    joints[:, Joint.LEFT_WRIST], joints[:, Joint.RIGHT_WRIST] = left_wrist, right_wrist

    sway = drift(rng, steps, 6, seconds=0.8) * np.array([0.04, 0.015, 0.04, 0.06, 0.10, 0.04])
    if rng.random() < 0.3:  # some players run on the spot together with the knight
        beat = 2 * np.pi * rng.uniform(1.8, 3.0) * np.arange(steps) / RATE_HZ
        sway[:, 1] += rng.uniform(0.01, 0.04) * np.abs(np.sin(beat))
        sway[:, 0] += rng.uniform(0.0, 0.03) * np.sin(beat)
    lean, turn, tilt = sway[:, 3], sway[:, 4] + state[:, 12] + rng.normal(0, 0.15), sway[:, 5]
    return Performance(rotate(joints, lean, -turn, tilt) + sway[:, None, :3], np.concatenate(labels))


def smooth_step(share: np.ndarray) -> np.ndarray:
    """How a hand really travels from rest to rest: slow, fast, slow (minimum-jerk profile)."""
    return share**3 * (10 - 15 * share + 6 * share**2)


def soften(values: np.ndarray, seconds: float) -> np.ndarray:
    """Round off corners, because no hand stops dead between two parts of one movement."""
    reach = max(1, round(3 * seconds * RATE_HZ))
    kernel = np.exp(-0.5 * (np.arange(-reach, reach + 1) / (seconds * RATE_HZ)) ** 2)
    kernel /= kernel.sum()
    padded = np.concatenate([np.repeat(values[:1], reach, 0), values, np.repeat(values[-1:], reach, 0)])
    return np.apply_along_axis(np.convolve, 0, padded, kernel, "valid")


def drift(rng: np.random.Generator, steps: int, columns: int, seconds: float) -> np.ndarray:
    """Slow random movement around zero with a spread of about one."""
    knots = rng.normal(0, 1, (max(4, int(steps / (seconds * RATE_HZ)) + 4), columns))
    position = np.linspace(0, len(knots) - 1.001, steps)
    lower = position.astype(int)
    share = smooth_step(position - lower)[:, None]
    return knots[lower] * (1 - share) + knots[lower + 1] * share
