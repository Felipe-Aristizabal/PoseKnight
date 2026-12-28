"""Draws the charts of the README from the result files. Nothing is measured here.

uv run python experiments/10_charts.py
"""

from __future__ import annotations

from collections.abc import Callable

from matplotlib.figure import Figure

from poseknight_vision.charts import pose, training
from poseknight_vision.charts.style import pigments, save
from poseknight_vision.paths import METRICS, PROJECT, read_result

TESTS = ("04_training_methods", "08_final_test")
IN_THE_GAME = "09_in_the_game"

# What has to be measured before a chart can be drawn.
CHARTS: dict[str, tuple[Callable[..., Figure], tuple[str, ...]]] = {
    "picture_quality": (pose.picture_quality, ("02_picture_quality",)),
    "kinds_of_training": (training.kinds_of_training, (*TESTS, IN_THE_GAME)),
    "mistakes": (training.mistakes, (*TESTS, IN_THE_GAME)),
    "amount_of_data": (training.amount_of_data, ("05_amount_of_data",)),
    "pixels_or_points": (training.pixels_or_points, ("07_pixels_or_points", "08_final_test")),
}


def main() -> None:
    with pigments():
        for name, (draw, results) in CHARTS.items():
            missing = [result for result in results if not (METRICS / f"{result}.json").exists()]
            if missing:
                print(f"skipped {name}, still to be measured: {', '.join(missing)}")
                continue
            path = save(draw(*map(read_result, results)), name)
            print(f"drew {path.relative_to(PROJECT).as_posix()}")


if __name__ == "__main__":
    main()
