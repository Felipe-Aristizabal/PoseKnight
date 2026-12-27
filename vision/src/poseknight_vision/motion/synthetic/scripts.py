"""What the made-up person does, written as short scripts of hand movements.

Lengths are metres. Axes start at the middle of the shoulders: x to the person's left, y up, z towards the
screen. Scripts describe a right-handed person, half of the recordings are mirrored afterwards.
"""

from __future__ import annotations

from collections.abc import Callable
from dataclasses import dataclass

import numpy as np

from poseknight_vision.domain.actions import Action
from poseknight_vision.motion.synthetic.body import Body

ELBOWS_DOWN = (np.array([0.5, -1.0, -0.2]), np.array([-0.5, -1.0, -0.2]))


@dataclass(frozen=True)
class Move:
    """Both hands travel from wherever they are to a new place."""

    seconds: float
    left: np.ndarray
    right: np.ndarray
    arc: float = 0.0  # how far the hands swing out towards the screen on the way
    turn: float = 0.0  # where the upper body turns to, radians, positive to the person's right
    elbows: tuple[np.ndarray, np.ndarray] = ELBOWS_DOWN  # which way each elbow points
    action: Action = Action.IDLE
    unsure_from: float = 0.0  # share of the move after which it may already be the action
    action_from: float = 0.0  # share of the move after which it certainly is the action


Hands = tuple[np.ndarray, np.ndarray]


Script = Callable[[np.random.Generator, Body, Hands], list[Move]]


def near(rng: np.random.Generator, x: float, y: float, z: float, spread: float = 0.05) -> np.ndarray:
    return np.array([x, y, z]) + rng.normal(0.0, spread, 3)


# Where the right hand starts and ends a cut.
CUTS = (
    ((-0.55, 0.05, 0.18), (0.35, -0.08, 0.30)),  # from right to left
    ((0.28, 0.02, 0.25), (-0.58, 0.00, 0.25)),  # from left to right
    ((-0.38, 0.42, 0.10), (0.28, -0.35, 0.30)),  # down to the left
    ((0.30, 0.38, 0.15), (-0.42, -0.32, 0.25)),  # down to the right
    ((-0.18, 0.48, 0.05), (-0.10, -0.32, 0.42)),  # straight down
    ((-0.40, -0.38, 0.18), (0.25, 0.34, 0.28)),  # up to the left
)


def slash(rng: np.random.Generator, body: Body, home: Hands) -> list[Move]:
    start, end = CUTS[rng.integers(len(CUTS))]
    first, last = near(rng, *start, 0.07), near(rng, *end, 0.08)
    grip = near(rng, 0.03, -0.08, 0.0, 0.02)
    two_handed = rng.random() < 0.45
    turn = rng.normal(0.0, 0.25)

    def left(right: np.ndarray) -> np.ndarray:
        return right + grip if two_handed else home[0] + rng.normal(0, 0.03, 3)

    moves = [Move(rng.uniform(0.18, 0.5), left(first), first, turn=turn)]
    if rng.random() < 0.4:
        moves.append(Move(rng.uniform(0.05, 0.4), left(first), first, turn=turn))
    cut = Move(
        rng.uniform(0.14, 0.36),
        left(last),
        last,
        arc=rng.uniform(0.05, 0.28),
        turn=-turn,
        action=Action.SLASH,
        unsure_from=0.15,
        action_from=0.45,
    )
    return [*moves, cut, Move(rng.uniform(0.06, 0.12), left(last), last, turn=-turn, action=Action.SLASH)]


def block(rng: np.random.Generator, body: Body, home: Hands) -> list[Move]:
    height, depth = rng.uniform(-0.06, 0.16), rng.uniform(0.16, 0.32)
    style = rng.integers(3)
    elbows = ELBOWS_DOWN
    if style == 0:  # forearms crossed
        left, right = near(rng, -0.08, height, depth, 0.03), near(rng, 0.08, height, depth, 0.03)
    elif style == 1:  # forearms side by side
        gap = rng.uniform(0.04, 0.12)
        left, right = near(rng, gap, height + 0.08, depth, 0.03), near(rng, -gap, height + 0.08, depth, 0.03)
    else:  # one forearm across the chest like a real shield, the other hand behind it
        left, right = (
            near(rng, -0.12, height, depth, 0.04),
            near(rng, -0.05, height - 0.06, depth - 0.05, 0.04),
        )
        elbows = (np.array([1.0, -0.35, 0.3]), ELBOWS_DOWN[1])
    pose = Move(
        rng.uniform(0.15, 0.42),
        left,
        right,
        arc=0.05,
        elbows=elbows,
        action=Action.BLOCK,
        unsure_from=0.4,
        action_from=0.72,
    )
    hold = [
        Move(
            rng.uniform(0.2, 0.6),
            left + rng.normal(0, 0.012, 3),
            right + rng.normal(0, 0.012, 3),
            elbows=elbows,
            action=Action.BLOCK,
        )
        for _ in range(rng.integers(1, 5))
    ]
    return [pose, *hold]


def shoot(rng: np.random.Generator, body: Body, home: Hands) -> list[Move]:
    sideways = np.radians(rng.uniform(15, 105))  # 0 aims at the screen, 90 to the person's left
    upwards = np.radians(rng.normal(3, 8))
    aim = np.array([np.sin(sideways) * np.cos(upwards), np.sin(upwards), np.cos(sideways) * np.cos(upwards)])
    bow = body.shoulders[0] + aim * rng.uniform(0.9, 0.99) * (body.upper_arm + body.forearm)
    string = bow - aim * rng.uniform(0.04, 0.16) + rng.normal(0, 0.02, 3)
    chin = body.nose + near(rng, -0.05, -0.08, -0.02, 0.035)
    turn = rng.uniform(0.0, 0.9)
    elbows = (ELBOWS_DOWN[0], -aim + np.array([-0.2, rng.uniform(0.0, 0.5), 0.0]))

    raise_bow = Move(rng.uniform(0.25, 0.7), bow, string, turn=turn, elbows=elbows)
    draw = Move(
        rng.uniform(0.25, 0.9),
        bow,
        chin,
        turn=turn,
        elbows=elbows,
        action=Action.SHOOT,
        unsure_from=0.4,
        action_from=0.68,
    )
    aim_still = Move(rng.uniform(0.08, 0.8), bow, chin, turn=turn, elbows=elbows, action=Action.SHOOT)
    release = Move(
        0.1, bow, chin - aim * rng.uniform(0.0, 0.12), turn=turn, elbows=elbows, action=Action.SHOOT
    )
    return [raise_bow, draw, aim_still, release]


def stay(rng: np.random.Generator, body: Body, home: Hands) -> list[Move]:
    return [
        Move(rng.uniform(0.3, 0.9), home[0] + rng.normal(0, 0.03, 3), home[1] + rng.normal(0, 0.03, 3))
        for _ in range(rng.integers(1, 4))
    ]


def touch_face(rng: np.random.Generator, body: Body, home: Hands) -> list[Move]:
    """Drinking, scratching, a phone at the ear: one hand at the head, like an archer, but no bow arm."""
    place = body.nose + near(rng, rng.uniform(-0.12, 0.05), rng.uniform(-0.1, 0.15), 0.04, 0.03)
    return [
        Move(rng.uniform(0.3, 0.8), home[0], place),
        Move(rng.uniform(0.2, 1.5), home[0], place + rng.normal(0, 0.02, 3)),
    ]


def reach_out(rng: np.random.Generator, body: Body, home: Hands) -> list[Move]:
    """An arm stretched out like the bow arm, while the other hand rests."""
    place = near(rng, rng.uniform(-0.75, 0.1), rng.uniform(-0.3, 0.4), rng.uniform(0.0, 0.45), 0.05)
    return [Move(rng.uniform(0.45, 1.1), home[0], place), Move(rng.uniform(0.1, 1.0), home[0], place)]


def move_slowly(rng: np.random.Generator, body: Body, home: Hands) -> list[Move]:
    """The path of a cut at a speed that is not a cut."""
    start, end = CUTS[rng.integers(len(CUTS))]
    return [
        Move(rng.uniform(0.5, 1.0), home[0], near(rng, *start, 0.06)),
        Move(rng.uniform(0.8, 1.8), home[0], near(rng, *end, 0.06), arc=0.1),
    ]


def wave(rng: np.random.Generator, body: Body, home: Hands) -> list[Move]:
    centre, width, beat = near(rng, -0.35, 0.28, 0.15), rng.uniform(0.04, 0.12), rng.uniform(0.13, 0.28)
    swings = [
        Move(beat, home[0], centre + np.array([side * width, 0, 0])) for side in [1, -1] * rng.integers(1, 5)
    ]
    return [Move(rng.uniform(0.3, 0.6), home[0], centre), *swings]


def clap(rng: np.random.Generator, body: Body, home: Hands) -> list[Move]:
    centre, beat = near(rng, 0.0, -0.08, 0.3), rng.uniform(0.1, 0.22)
    moves = []
    for gap in [0.16, 0.03] * rng.integers(2, 6):
        side = np.array([gap, 0.0, 0.0])
        moves.append(Move(beat, centre + side, centre - side))
    return moves


def stretch(rng: np.random.Generator, body: Body, home: Hands) -> list[Move]:
    x, y = rng.uniform(0.1, 0.6), rng.uniform(0.2, 0.6)
    left, right = near(rng, x, y, 0.0), near(rng, -x, y, 0.0)
    return [Move(rng.uniform(0.4, 1.0), left, right), Move(rng.uniform(0.2, 1.0), left, right)]


def punch(rng: np.random.Generator, body: Body, home: Hands) -> list[Move]:
    """Fast like a cut, but straight at the screen and back."""
    guard, hit = near(rng, -0.16, 0.0, 0.22, 0.03), near(rng, -0.05, 0.05, 0.6, 0.04)
    beat = rng.uniform(0.1, 0.2)
    return [Move(0.3, home[0], guard), Move(beat, home[0], hit), Move(beat * 1.3, home[0], guard)]


ACTIONS: tuple[Script, ...] = (slash, block, shoot)


OTHERS: tuple[Script, ...] = (stay, touch_face, reach_out, move_slowly, wave, clap, stretch, punch)


OTHER_WEIGHTS = np.array([0.28, 0.15, 0.15, 0.14, 0.08, 0.06, 0.09, 0.05])


# Where the hands rest between movements: ready to fight, hanging down, on the desk.
HOMES = (
    ((0.09, -0.22, 0.28), (-0.11, -0.20, 0.30)),
    ((0.24, -0.50, 0.06), (-0.24, -0.50, 0.06)),
    ((0.16, -0.36, 0.34), (-0.16, -0.36, 0.34)),
)


def random_moves(rng: np.random.Generator, body: Body, movements: int) -> list[Move]:
    """A player's session in small: actions and ordinary movements in random order."""
    chosen = HOMES[rng.choice(len(HOMES), p=[0.5, 0.25, 0.25])]
    home = (near(rng, *chosen[0], 0.04), near(rng, *chosen[1], 0.04))
    moves = stay(rng, body, home)
    for _ in range(movements):
        is_action = rng.random() < 0.55
        script = (
            ACTIONS[rng.integers(len(ACTIONS))]
            if is_action
            else OTHERS[rng.choice(len(OTHERS), p=OTHER_WEIGHTS)]
        )
        moves += script(rng, body, home)
        if rng.random() < 0.75:
            moves.append(
                Move(
                    rng.uniform(0.25, 0.7), home[0] + rng.normal(0, 0.03, 3), home[1] + rng.normal(0, 0.03, 3)
                )
            )
    return moves
