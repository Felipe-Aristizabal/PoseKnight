import re
import runpy
from itertools import combinations
from typing import Any

import pytest
from matplotlib.figure import Figure
from matplotlib.text import Text

from poseknight_vision.paths import PROJECT
from poseknight_vision.report import mistakes, pose, tables, training
from poseknight_vision.report.style import pigments, save

README = PROJECT.parent / "README.md"
GAME = {"method": "masked_first"}
TITLES = {
    "masked_first": "Self-supervised first, then real",
    "mixed": "Real and made-up together",
    "rules": "Hand-written rules",
    "synthetic": "Made-up movements",
}


def row(title: str, score: float, **more: Any) -> dict[str, Any]:
    confusion = [[90, 5, 0, 5], [40, 60, 0, 0], [0, 0, 0, 0], [20, 10, 0, 70]]
    interval = [score - 0.05, score + 0.04]
    return {"title": title, "macro_f1": score, "macro_f1_interval": interval, "confusion": confusion, **more}


def a_test(part: str = "recognisers") -> dict[str, Any]:
    rows = {name: row(title, 0.8 - 0.12 * place) for place, (name, title) in enumerate(TITLES.items())}
    return {"clips": 3390, part: rows}


def amounts() -> dict[str, Any]:
    methods = {"real_varied": "Real clips, varied", "synthetic_first": "Made-up first, then real"}
    runs = {
        f"{method}-{share}": row(title, 0.65 + 0.15 * share, method=method, share=share)
        for method, title in methods.items()
        for share in (0.05, 0.1, 0.25, 0.5, 1.0)
    }
    return {"clips": 3390, "runs": runs}


def classes() -> dict[str, Any]:
    names = {
        "utd_mhad": {"slash": "swipe to the right", "block": "cross the arms", "idle": "circle in the air"},
        "hmdb51": {"slash": "swing baseball", "shoot": "shoot bow", "idle": "brush hair"},
        "ucf101": {"slash": "tennis swing", "shoot": "archery", "idle": "boxing speed bag"},
    }
    rows = [
        {
            "collection": c,
            "title": title,
            "move": move,
            "right": [0.6, 0.3, 1.0],
            "first_reactions": [0.6, 0.4, 0, 0],
        }
        for c, moves in names.items()
        for move, title in moves.items()
    ]
    return {"classes": rows, "swings_in_films": [{"right": [0.5, 0.3, 0.95]}] * 3}


def pictures() -> dict[str, Any]:
    levels = {"dim light": [0.15, 0.05, 0.015], "motion blur": [0.02, 0.05, 0.1]}
    levels |= {"compression": [25, 10, 4], "low resolution": [160, 96, 56]}
    scores = [[0.8, 0.77, 0.83], [0.6, 0.57, 0.63], [0.3, 0.27, 0.33]]
    model = {"clean": [0.88, 0.86, 0.9], **dict.fromkeys(levels, scores)}
    return {"pictures": 483, "levels": levels, "models": dict.fromkeys(pose.NAMES, model)}


def draw(name: str) -> Figure:
    return {
        "kinds": lambda: training.kinds_of_training(a_test(), a_test(), GAME),
        "mistakes": lambda: mistakes.confusions(a_test(), a_test(), GAME),
        "reasons": lambda: mistakes.reasons(classes()),
        "amount": lambda: training.amount_of_data(amounts()),
        "pictures": lambda: pose.picture_quality(pictures()),
    }[name]()


@pytest.mark.parametrize("name", ["kinds", "mistakes", "reasons", "amount", "pictures"])
def test_every_word_is_on_the_paper_and_on_no_other(name: str) -> None:
    with pigments():
        figure = draw(name)
        figure.draw_without_rendering()
        words = [text for text in figure.findobj(Text) if text.get_visible() and text.get_text().strip()]
        boxes = {text: text.get_window_extent() for text in words}
        for text, box in boxes.items():
            assert box.x0 >= 0 and box.x1 <= figure.bbox.x1, text.get_text()
            assert box.y0 >= 0 and box.y1 <= figure.bbox.y1, text.get_text()
        for one, other in combinations(words, 2):
            across = min(boxes[one].x1, boxes[other].x1) - max(boxes[one].x0, boxes[other].x0)
            assert across <= 0 or _apart(boxes[one], boxes[other]), (one.get_text(), other.get_text())


def _apart(one: Any, other: Any) -> bool:
    """The letters have much air above and below, so only half the height of their boxes is really used."""
    distance = abs((one.y0 + one.y1) / 2 - (other.y0 + other.y1) / 2)
    return distance >= (one.height + other.height) / 4


def test_the_same_numbers_give_the_same_file(tmp_path: Any) -> None:
    with pigments():
        first = save(draw("kinds"), "first", tmp_path).read_bytes()
        second = save(draw("kinds"), "second", tmp_path).read_bytes()
    assert first == second


def test_a_table_replaces_only_what_is_between_its_marks() -> None:
    text = "Before\n<!-- table: one -->\nold\n<!-- end: one -->\nAfter"
    filled = tables.fill(text, "one", "| new |")
    assert filled == "Before\n<!-- table: one -->\n| new |\n<!-- end: one -->\nAfter"
    assert tables.fill(filled, "one", "| new |") == filled


def test_a_table_without_marks_is_an_error() -> None:
    with pytest.raises(ValueError, match="table: one"):
        tables.fill("nothing here", "one", "| new |")


def test_what_the_game_uses_is_bold() -> None:
    more = {"recall_slash": 0.5, "recall_block": None, "recall_shoot": 0.7, "false_alarms_per_minute": 1.2}
    test = {"recognisers": {name: row(name, 0.7, **more) for name in ("rules", "masked_first")}}
    lines = tables.kinds_of_training(test, test, GAME).splitlines()
    assert [line for line in lines if "**" in line] == [line for line in lines if "masked_first" in line]
    assert "no clips" in lines[-1]


def test_a_recogniser_without_a_result_is_not_hidden() -> None:
    both = {"points": row("Seven points", 0.7), "pixels_fine_tuned": row("Trained further", 0.6)}
    price = {"parameters": 5_000_000, "cpu_ms": 5.0, "cuda_ms": 6.0}
    table = tables.pixels_or_points(
        {"recognisers": {"points": both["points"]}},
        {"pixels_or_points": both},
        {"points": price, "pixels": price},
    )
    assert "| Trained further | not measured | 0.60" in table


def test_the_readme_says_what_the_result_files_say() -> None:
    text = README.read_text(encoding="utf-8")
    with_tables = runpy.run_path(str(PROJECT / "experiments" / "11_report.py"))["with_tables"]
    assert with_tables(text) == text


def test_every_file_the_readme_shows_or_links_is_there() -> None:
    links = re.findall(r"\]\(([^)#]+)\)", README.read_text(encoding="utf-8"))
    files = [link for link in links if "://" not in link and not link.startswith("../")]
    assert files and [link for link in files if not (README.parent / link).exists()] == []
