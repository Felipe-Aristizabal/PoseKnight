"""Draws the charts of the README and fills its tables from the result files. Nothing is measured here.

uv run python experiments/11_report.py
"""

from __future__ import annotations

from collections.abc import Callable
from functools import partial

from matplotlib.figure import Figure

from poseknight_vision.paths import METRICS, PROJECT, read_result
from poseknight_vision.pose.catalogue import CHOSEN
from poseknight_vision.report import mistakes, pose, tables, training
from poseknight_vision.report.style import pigments, save

README = PROJECT.parent / "README.md"
TESTS = ("04_training_methods", "08_final_test")
IN_THE_GAME = "09_in_the_game"

# What has to be measured before a chart can be drawn or a table can be written.
CHARTS: dict[str, tuple[Callable[..., Figure], tuple[str, ...]]] = {
    "picture_quality": (pose.picture_quality, ("02_picture_quality",)),
    "kinds_of_training": (training.kinds_of_training, (*TESTS, IN_THE_GAME)),
    "mistakes": (mistakes.confusions, (*TESTS, IN_THE_GAME)),
    "reasons": (mistakes.reasons, ("10_mistakes",)),
    "amount_of_data": (training.amount_of_data, ("05_amount_of_data",)),
    "pixels_or_points": (training.pixels_or_points, ("07_pixels_or_points", "08_final_test")),
}
TABLES: dict[str, tuple[Callable[..., str], tuple[str, ...]]] = {
    "collections": (tables.collections, ("03_movements",)),
    "pose_models": (partial(tables.pose_models, chosen=CHOSEN), ("01_pose_models",)),
    "kinds_of_training": (tables.kinds_of_training, (*TESTS, IN_THE_GAME)),
    "network_shapes": (partial(tables.network_shapes, chosen="tcn"), ("06_network_shapes",)),
    "pixels_or_points": (tables.pixels_or_points, ("07_pixels_or_points", "08_final_test", "07_cost")),
}


def main() -> None:
    with pigments():
        for name, (draw, results) in CHARTS.items():
            if _measured(name, results):
                path = save(draw(*map(read_result, results)), name)
                print(f"drew {path.relative_to(PROJECT).as_posix()}")
    README.write_text(with_tables(README.read_text(encoding="utf-8")), encoding="utf-8", newline="\n")


def with_tables(text: str) -> str:
    """The README with every table as the result files say."""
    for name, (write, results) in TABLES.items():
        if _measured(name, results):
            text = tables.fill(text, name, write(*map(read_result, results)))
    return text


def _measured(name: str, results: tuple[str, ...]) -> bool:
    missing = [result for result in results if not (METRICS / f"{result}.json").exists()]
    if missing:
        print(f"skipped {name}, still to be measured: {', '.join(missing)}")
    return not missing


if __name__ == "__main__":
    main()
