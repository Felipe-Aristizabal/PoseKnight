"""Where the recogniser of the game still fails, and why."""

from __future__ import annotations

from typing import Any

import numpy as np
from matplotlib.axes import Axes
from matplotlib.colors import LinearSegmentedColormap
from matplotlib.figure import Figure

from poseknight_vision.report.style import (
    BILLET,
    CHOSEN,
    INK,
    LOZENGE,
    NOTE,
    OTHER,
    PAPER,
    ROUNDEL,
    key,
    mark,
    name_rows,
    page,
    panel,
    span,
    write,
)

MOVES = ("Nothing", "Sword", "Shield", "Bow")
WASH = LinearSegmentedColormap.from_list("wash", ["#E8DFC8", "#8FA9C2", OTHER])
SHAPES = {"slash": ("Sword", LOZENGE), "block": ("Shield", BILLET), "shoot": ("Bow", ROUNDEL)}
PLACES = {"utd_mhad": "in a laboratory", "hmdb51": "in films", "ucf101": "on the web"}


def confusions(known: dict[str, Any], unseen: dict[str, Any], game: dict[str, Any]) -> Figure:
    """What the game did when a person did something else."""
    figure = page(
        5.4,
        "The weak points: missed swings, bows taken for swords",
        "What the game did first in each clip, in percent of the clips with that move.",
    )
    tests = [(known, "New people and films"), (unseen, "A whole new collection")]
    for column, (test, title) in enumerate(tests):
        axes = panel(figure, 1.5 + column * 4.65, 1.9, 3.4, 2.6, title)
        _shares(axes, np.array(test["recognisers"][game["method"]]["confusion"], dtype=float))
        axes.set_xlabel("What the knight did")
        if column == 0:
            axes.set_ylabel("What the person did", labelpad=60)
    return figure


def _readable_on(share: float) -> str:
    """White where the wash is dark. Both are at least 4.5 times lighter or darker than what is under them."""
    return PAPER if share > 78 else INK


def _shares(axes: Axes, table: np.ndarray) -> None:
    clips = table.sum(axis=1, keepdims=True)
    shares = np.divide(100 * table, clips, out=np.full_like(table, np.nan), where=clips > 0)
    axes.imshow(np.ma.masked_invalid(shares), cmap=WASH, vmin=0, vmax=100, aspect="auto")
    axes.set_xticks(range(len(MOVES)), MOVES)
    axes.tick_params(axis="x", colors=INK)
    name_rows(axes, dict(enumerate(MOVES)))
    axes.set_xticks(np.arange(len(MOVES) + 1) - 0.5, minor=True)
    axes.set_yticks(np.arange(len(MOVES) + 1) - 0.5, minor=True)
    axes.grid(which="minor", color=PAPER, linewidth=3)
    axes.tick_params(which="minor", length=0)
    axes.spines["bottom"].set_visible(False)
    for (row, column), share in np.ndenumerate(shares):
        if np.isfinite(share):
            write(axes, column, row, f"{share:.0f}", _readable_on(share))
        elif column == 0:
            write(axes, 1.5, row, "no clips with this move", NOTE)


def reasons(results: dict[str, Any]) -> Figure:
    """Which moves were found, what hidden hands do to that, and what was taken for a move."""
    moves = [row for row in results["classes"] if row["move"] in SHAPES]
    step, top, left, width = 0.42, 2.35, 2.55, 2.5
    figure = page(
        top + step * (len(moves) + len(PLACES)) + 0.75,
        "Easy in a laboratory, hard in a film",
        "In percent of the clips, with the 95 % interval.",
    )
    key(figure, 0.62, 1.42, [(name, CHOSEN, shape, False) for name, shape in SHAPES.values()])

    rows, names, places, y = [], {}, {}, 0
    for collection, place in PLACES.items():
        places[y] = place
        for row in sorted(
            (row for row in moves if row["collection"] == collection), key=lambda row: -row["right"][0]
        ):
            y += 1
            rows.append((y, row))
            names[y] = row["title"]
        y += 1
    axes = _found(figure, left, top, width, step * y, y, "Moves that were found")
    name_rows(axes, places, NOTE)
    name_rows(axes, names)
    for y, row in rows:
        _range(axes, y, row["right"], SHAPES[row["move"]][1])

    beside, narrow = 7.1, 2.45
    swings = results["swings_in_films"]
    axes = _found(figure, beside, top, narrow, step * len(swings), len(swings), "Strokes found in films")
    name_rows(axes, dict(enumerate(("hands hidden", "in between", "hands in sight"))))
    for y, row in enumerate(swings):
        _range(axes, y, row["right"], LOZENGE, numbered=True)

    quiet = [row for row in results["classes"] if row["move"] == "idle"]
    worst = sorted(quiet, key=lambda row: row["right"][0])[:3]
    axes = _found(figure, beside, top + 2.85, narrow, step * len(worst), len(worst), "Taken for a move")
    name_rows(axes, {y: row["title"] for y, row in enumerate(worst)})
    for y, row in enumerate(worst):
        right, low, high = row["right"]
        moves_seen = dict(zip(SHAPES, row["first_reactions"][1:], strict=True))
        _range(
            axes,
            y,
            [1 - right, 1 - high, 1 - low],
            SHAPES[max(moves_seen, key=moves_seen.__getitem__)][1],
            numbered=True,
        )
    return figure


def _found(
    figure: Figure, left: float, top: float, width: float, height: float, rows: int, title: str
) -> Axes:
    axes = panel(figure, left, top, width, height, title)
    axes.set(xlim=(0, 104), ylim=(rows - 0.5, -0.5), xticks=[0, 25, 50, 75, 100], yticks=[])
    axes.grid(axis="x")
    return axes


def _range(axes: Axes, y: float, share: list[float], shape: str, numbered: bool = False) -> None:
    middle, low, high = (100 * value for value in share)
    span(axes, low, high, y, CHOSEN)
    mark(axes, middle, y, CHOSEN, shape)
    if numbered:
        write(axes, high, y, f"{middle:.0f}", right=10)
