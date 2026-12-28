"""Paper, ink and pigments of the game (``DESIGN.md``), so that the study and the game look like one work.

The colours keep their meaning in every chart: vermilion is what the game uses, azurite is what it was
compared with. Whoever cannot tell colours apart still has the shapes, the order and the names.
"""

from __future__ import annotations

from collections.abc import Generator
from contextlib import contextmanager
from pathlib import Path
from typing import Any

from matplotlib import rc_context
from matplotlib.axes import Axes
from matplotlib.figure import Figure
from matplotlib.font_manager import FontProperties, fontManager
from matplotlib.lines import Line2D
from matplotlib.patches import Polygon
from matplotlib.text import Text

from poseknight_vision.paths import FIGURES, PROJECT

PAPER, INK, NOTE, GRID = "#F2ECDC", "#1D130E", "#5E5048", "#DED2B4"
CHOSEN, OTHER, THIRD = "#C4381F", "#1A5288", "#2D7843"
ROUNDEL, BILLET, LOZENGE = "o", "s", "D"

TEXT_SIZE = 16
HALF_A_LETTER = 0.31 * TEXT_SIZE  # from the baseline to the middle of a capital, in points

FONTS = PROJECT.parent / "game" / "Assets" / "_PoseKnight" / "Art" / "UI" / "Fonts"
TITLE = FontProperties(fname=str(FONTS / "GrenzeGotisch.ttf"), size=24)
TEXT = FONTS / "Grenze.ttf"
WIDTH = 10.0
MARGIN = 0.4


@contextmanager
def pigments() -> Generator[None]:
    fontManager.addfont(str(TEXT))
    looks: dict[Any, Any] = {
        "font.family": FontProperties(fname=str(TEXT)).get_name(),
        "font.size": TEXT_SIZE,
        "font.weight": 700,
        "axes.labelweight": 700,
        "axes.titleweight": 700,
        "text.color": INK,
        "axes.facecolor": "none",
        "axes.edgecolor": GRID,
        "axes.labelcolor": NOTE,
        "axes.labelsize": TEXT_SIZE,
        "axes.labelpad": 0,
        "xtick.color": NOTE,
        "ytick.color": NOTE,
        "grid.color": GRID,
        "grid.linewidth": 1.0,
        "lines.solid_capstyle": "round",
        "lines.solid_joinstyle": "round",
        # The same numbers always give the same file.
        "svg.fonttype": "path",
        "svg.hashsalt": "poseknight",
    }
    with rc_context(looks):
        yield


def page(height: float, title: str, note: str) -> Figure:
    """A sheet of paper with what the chart says at its head. All sizes are in inches."""
    figure = Figure(figsize=(WIDTH, height), facecolor=PAPER, edgecolor=INK, linewidth=3)
    figure.text(MARGIN / WIDTH, 1 - 0.62 / height, title, fontproperties=TITLE)
    figure.text(MARGIN / WIDTH, 1 - 0.95 / height, note, color=NOTE)
    return figure


def panel(figure: Figure, left: float, top: float, width: float, height: float, title: str = "") -> Axes:
    """Axes at a place on the sheet, measured from its upper left corner."""
    sheet = float(figure.get_figheight())
    axes = figure.add_axes((left / WIDTH, 1 - (top + height) / sheet, width / WIDTH, height / sheet))
    for side in ("top", "right", "left"):
        axes.spines[side].set_visible(False)
    axes.tick_params(axis="x", length=0, pad=-1)
    axes.tick_params(axis="y", length=0, pad=6)
    axes.set_axisbelow(True)
    if title:
        axes.set_title(title, loc="left", fontsize=18, color=INK, pad=10)
    return axes


def write(axes: Axes, x: float, y: float, text: str, colour: str = INK, right: float = 0.0) -> None:
    """Text whose capitals stand in the middle of a row. ``right`` moves it aside by so many points."""
    side = "left" if right else "center"
    place, offset = (x, y), (right, -HALF_A_LETTER)
    axes.annotate(
        text, place, xytext=offset, textcoords="offset points", ha=side, va="baseline", color=colour
    )


def name_rows(axes: Axes, names: dict[float, str], colour: str = INK) -> None:
    """The names of the rows of a panel. The letters are tall, the library alone would hang them too low."""
    axes.set_yticks(list(names), labels=[""] * len(names))
    for y, name in names.items():
        axes.annotate(
            name,
            (0, y),
            xycoords=("axes fraction", "data"),
            xytext=(-9, -HALF_A_LETTER),
            textcoords="offset points",
            ha="right",
            va="baseline",
            color=colour,
        )


def label(figure: Figure, right: float, middle: float, text: str, colour: str = INK) -> Text:
    """The name of a row at the side of a panel, in inches from the upper left corner."""
    baseline = middle + HALF_A_LETTER / 72
    sheet = float(figure.get_figheight())
    return figure.text(right / WIDTH, 1 - baseline / sheet, text, color=colour, ha="right", va="baseline")


def mark(axes: Axes, x: float, y: float, colour: str, shape: str = ROUNDEL) -> None:
    size = 11 if shape == ROUNDEL else 9.5
    axes.plot(x, y, shape, color=colour, markersize=size, markeredgecolor=PAPER, markeredgewidth=2, zorder=4)


def span(axes: Axes, low: float, high: float, y: float, colour: str) -> None:
    """Where the true value lies in 95 of 100 cases."""
    axes.plot([low, high], [y, y], color=colour, alpha=0.32, linewidth=6, zorder=3)


def pennon(figure: Figure, right: float, middle: float, text: str) -> None:
    """The chosen one is named on a red cloth, like the chosen entry of the menu."""
    sheet = float(figure.get_figheight())
    box = label(figure, right, middle, text, PAPER).get_window_extent()
    dots = float(figure.dpi)
    left, high = box.x0 / dots - 0.14, 0.17
    corners = [
        (left - 0.16, middle - high),
        (right + 0.12, middle - high),
        (right + 0.12, middle + high),
        (left - 0.16, middle + high),
        (left, middle),
    ]
    cloth = [(x / WIDTH, 1 - y / sheet) for x, y in corners]
    figure.add_artist(Polygon(cloth, closed=True, facecolor=CHOSEN, edgecolor=INK, linewidth=2, zorder=0))


def key(figure: Figure, left: float, middle: float, entries: list[tuple[str, str, str, bool]]) -> None:
    """Name, colour and shape of every line, and whether it is drawn hollow."""
    sheet = float(figure.get_figheight())
    for name, colour, shape, hollow in entries:
        dot = Line2D(
            [left / WIDTH],
            [1 - middle / sheet],
            marker=shape,
            color=colour,
            markersize=9,
            markerfacecolor=PAPER if hollow else colour,
            markeredgewidth=1.5,
        )
        figure.add_artist(dot)
        baseline = 1 - (middle + HALF_A_LETTER / 72) / sheet
        text = figure.text((left + 0.17) / WIDTH, baseline, name, va="baseline")
        left = text.get_window_extent().x1 / float(figure.dpi) + 0.45


def save(figure: Figure, name: str, folder: Path = FIGURES) -> Path:
    folder.mkdir(parents=True, exist_ok=True)
    path = folder / f"{name}.svg"
    figure.savefig(path, facecolor=PAPER, edgecolor=INK, metadata={"Date": None})
    text = path.read_text(encoding="utf-8")
    path.write_text(
        "\n".join(line.rstrip() for line in text.splitlines()) + "\n", encoding="utf-8", newline="\n"
    )
    return path
