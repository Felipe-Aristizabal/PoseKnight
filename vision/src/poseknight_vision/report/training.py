"""Which kind of training is best, and where the best one still fails."""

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
    NOTE,
    OTHER,
    PAPER,
    ROUNDEL,
    key,
    label,
    mark,
    name_rows,
    page,
    panel,
    pennon,
    span,
    write,
)

MOVES = ("Nothing", "Sword", "Shield", "Bow")
WASH = LinearSegmentedColormap.from_list("wash", ["#E8DFC8", "#8FA9C2", OTHER])


def kinds_of_training(known: dict[str, Any], unseen: dict[str, Any], game: dict[str, Any]) -> Figure:
    chosen = game["method"]
    return _ladder(
        "Real clips decide, tricks add little",
        "Macro-F1 with its 95 % interval: 1 would mean every move found and nothing imagined.",
        {
            "New people and films": (known["recognisers"], f"{known['clips']:,} clips"),
            "A whole new collection": (unseen["recognisers"], f"{unseen['clips']:,} clips"),
        },
        chosen,
        numbered={chosen, "rules", "synthetic"},
    )


def pixels_or_points(known: dict[str, Any], unseen: dict[str, Any]) -> Figure:
    return _ladder(
        "Who sees the pixels knows more",
        "Macro-F1 with its 95 % interval, five decisions per second.",
        {
            "New people and films": (known["recognisers"], f"{known['clips']:,} clips"),
            "A whole new collection": (unseen["pixels_or_points"], f"{unseen['clips']:,} clips"),
        },
        "points",
        numbered=set(known["recognisers"]),
    )


Test = tuple[dict[str, Any], str]  # rows by name, and what they were tested on


def _ladder(title: str, note: str, tests: dict[str, Test], chosen: str, numbered: set[str]) -> Figure:
    """One rung per recogniser, the best on top, the same rungs for every test."""
    first = next(iter(tests.values()))[0]
    names = sorted(first, key=lambda name: -first[name]["macro_f1"])
    step, top, left, width = 0.46, 1.9, 3.7, 2.85
    height = step * len(names)
    figure = page(top + height + 0.92, title, note)
    for column, (heading, (rows, size)) in enumerate(tests.items()):
        axes = panel(figure, left + column * (width + 0.2), top, width, height, heading)
        axes.set(
            xlim=(0.32, 0.88), ylim=(len(names) - 0.5, -0.5), yticks=[], xticks=[0.4, 0.5, 0.6, 0.7, 0.8]
        )
        axes.grid(axis="x")
        axes.set_xlabel(size)
        for place, name in enumerate(names):
            score, (low, high) = rows[name]["macro_f1"], rows[name]["macro_f1_interval"]
            colour = CHOSEN if name == chosen else OTHER
            span(axes, low, high, place, colour)
            mark(axes, score, place, colour)
            if name in numbered:
                write(axes, high, place, f"{score:.2f}", right=10)
    for place, name in enumerate(names):
        name_it = pennon if name == chosen else label
        name_it(figure, left - 0.3, top + step * (place + 0.5), first[name]["title"])
    return figure


def amount_of_data(results: dict[str, Any]) -> Figure:
    """How the score grows with the number of real clips, for one kind of training per line."""
    runs = list(results["runs"].values())
    methods = list(dict.fromkeys(run["method"] for run in runs))
    looks = dict(zip(methods, [(CHOSEN, ROUNDEL), (OTHER, BILLET)], strict=True))
    figure = page(
        5.2,
        "Every doubling of the clips still helps",
        "Macro-F1 with its 95 % interval on new people and films.",
    )
    names = {run["method"]: run["title"] for run in runs}
    key(figure, 0.62, 1.35, [(names[method], *looks[method], False) for method in methods])
    axes = panel(figure, 0.95, 1.85, 8.4, 2.45)
    axes.set_xscale("log")
    shares = sorted({run["share"] for run in runs})
    axes.minorticks_off()
    axes.set_xticks(shares, [f"{share:.0%}".replace("%", " %") for share in shares])
    axes.set(xlim=(shares[0] * 0.92, 1.18), ylim=(0.55, 0.85))
    name_rows(axes, {0.6: "0.6", 0.7: "0.7", 0.8: "0.8"}, NOTE)
    axes.grid(axis="y")
    axes.set_xlabel(f"share of the {results['clips']:,} real clips")
    for method in reversed(methods):
        line = sorted((run for run in runs if run["method"] == method), key=lambda run: run["share"])
        x, y = [run["share"] for run in line], [run["macro_f1"] for run in line]
        low, high = zip(*(run["macro_f1_interval"] for run in line), strict=True)
        colour, shape = looks[method]
        axes.fill_between(x, low, high, color=colour, alpha=0.12, linewidth=0)
        axes.plot(x, y, "-", color=colour, linewidth=2)
        for place in zip(x, y, strict=True):
            mark(axes, *place, colour, shape)
    return figure


def mistakes(known: dict[str, Any], unseen: dict[str, Any], game: dict[str, Any]) -> Figure:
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
