"""Which ready-made network sees a player's arms best, also in a bad picture."""

from __future__ import annotations

from typing import Any

import numpy as np
from matplotlib.figure import Figure

from poseknight_vision.report.style import (
    BILLET,
    CHOSEN,
    LOZENGE,
    NOTE,
    OTHER,
    PAPER,
    ROUNDEL,
    THIRD,
    key,
    name_rows,
    page,
    panel,
    write,
)

# One colour and one shape per family. The lighter model of a family is drawn hollow.
FAMILIES = {"rtmpose": (CHOSEN, ROUNDEL), "movenet": (OTHER, BILLET), "blazepose": (THIRD, LOZENGE)}
NAMES = {
    "rtmpose-small": "RTMPose small",
    "movenet-thunder": "MoveNet Thunder",
    "blazepose-full": "BlazePose full",
    "blazepose-lite": "BlazePose lite",
}
HOLLOW = {"blazepose-lite"}
DAMAGES = {  # title, unit, the undamaged picture, and what to multiply a level with
    "dim light": ("Dim light", "% of the light", "100", 100),
    "motion blur": ("Moving hands", "blur, % of the height", "0", 100),
    "low resolution": ("Few pixels", "rows of pixels", "all", 1),
    "compression": ("Compression", "JPEG quality", "full", 1),
}


def picture_quality(results: dict[str, Any]) -> Figure:
    """Four ways to spoil a picture, side by side on one scale."""
    figure = page(
        5.0,
        "Darkness and fast hands hurt most",
        f"How close the found joints are to the marked ones in {results['pictures']} pictures. 1 is perfect.",
    )
    entries = [(NAMES[name], *FAMILIES[name.split("-")[0]], name in HOLLOW) for name in NAMES]
    key(figure, 0.62, 1.35, entries)
    width, gap, left = 1.95, 0.28, 0.85
    for column, (damage, (title, unit, clean, factor)) in enumerate(DAMAGES.items()):
        axes = panel(figure, left + column * (width + gap), 2.2, width, 1.95, title)
        axes.set(xlim=(-0.3, 3.85), ylim=(0, 1))
        axes.set_xticks(range(4), [clean, *(f"{factor * level:g}" for level in results["levels"][damage])])
        scale = {0: "0", 0.25: "", 0.5: "0.5", 0.75: "", 1: "1"}
        name_rows(axes, scale if column == 0 else dict.fromkeys(scale, ""), NOTE)
        axes.grid(axis="y")
        axes.set_xlabel(unit)
        for name in reversed(NAMES):
            row = results["models"][name]
            scores = np.array([row["clean"], *row[damage]])
            colour, shape = FAMILIES[name.split("-")[0]]
            axes.fill_between(range(4), scores[:, 1], scores[:, 2], color=colour, alpha=0.12, linewidth=0)
            face = PAPER if name in HOLLOW else colour
            axes.plot(
                range(4),
                scores[:, 0],
                shape + "-",
                color=colour,
                linewidth=2,
                markersize=8,
                markerfacecolor=face,
                markeredgecolor=colour if name in HOLLOW else PAPER,
                markeredgewidth=1.5,
            )
        best = results["models"]["rtmpose-small"][damage][-1][0]
        write(axes, 3, best, f"{best:.2f}", right=9)
    return figure
