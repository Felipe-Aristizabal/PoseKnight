"""The tables of the README. They are written from the result files, so no number is ever typed by hand."""

from __future__ import annotations

from collections.abc import Callable, Iterable, Sequence
from typing import Any

MOVES = ("slash", "block", "shoot")
COLLECTIONS = {
    "utd_mhad": ("UTD-MHAD", "students in a laboratory", "training and tests"),
    "hmdb51": ("HMDB51", "scenes from films", "training and tests"),
    "ucf101": ("UCF101", "videos from the web", "only the final test"),
}


def fill(text: str, name: str, table: str) -> str:
    """Puts a table between its two marks in a Markdown text."""
    start, end = f"<!-- table: {name} -->", f"<!-- end: {name} -->"
    if text.count(start) != 1 or text.count(end) != 1:
        raise ValueError(f"the text needs exactly one {start} and one {end}")
    before, rest = text.split(start)
    return f"{before}{start}\n{table}\n{end}{rest.split(end)[1]}"


def collections(results: dict[str, Any]) -> str:
    rows = []
    for name, (title, what, use) in COLLECTIONS.items():
        part = results[name]
        moves = [str(part["per_action"].get(move, 0)) for move in MOVES]
        size = [f"{part['usable']:,}", str(part["people_or_films"]), f"{part['minutes']:.0f}"]
        rows.append([title, what, *size, *moves, use])
    head = ["Collection", "What is in it", "Clips", "People or films", "Minutes", "Sword", "Shield", "Bow"]
    return _table([*head, "Used for"], rows, words=(0, 1, 8))


def pose_models(results: dict[str, Any], chosen: str) -> str:
    rows = []
    for name, row in _best_first(results["models"], lambda row: row["joint_similarity"][0]):
        speed = [f"{row[device]['median_ms']:.1f} ms" if row[device] else "none" for device in ("cpu", "gpu")]
        cells = [
            row["title"],
            _interval(*row["joint_similarity"]),
            f"{row['wrist_similarity'][0]:.2f}",
            *speed,
        ]
        rows.append(_strong(cells, name == chosen))
    return _table(["Network", "All joints", "Wrists", "Processor", "Graphics card"], rows)


def kinds_of_training(known: dict[str, Any], unseen: dict[str, Any], game: dict[str, Any]) -> str:
    rows = []
    for name, row in _best_first(known["recognisers"], lambda row: row["macro_f1"]):
        final = unseen["recognisers"][name]
        cells = [row["title"], _score(row), _score(final)]
        cells += [_percent(row[f"recall_{move}"]) for move in MOVES]
        cells += [f"{test['false_alarms_per_minute']:.1f}" for test in (row, final)]
        rows.append(_strong(cells, name == game["method"]))
    head = ["Kind of training", "New people and films", "A whole new collection", "Sword", "Shield", "Bow"]
    return _table([*head, "False alarms per minute", "in the new collection"], rows)


def network_shapes(results: dict[str, Any], chosen: str) -> str:
    rows = []
    for name, row in _best_first(results["networks"], lambda row: row["macro_f1"]):
        cells = [row["title"], _score(row), f"{row['weights']:,}", f"{row['cpu_ms']:.1f} ms"]
        rows.append(_strong(cells, name == chosen))
    return _table(["Network", "New people and films", "Weights", "One decision"], rows)


def pixels_or_points(known: dict[str, Any], unseen: dict[str, Any], cost: dict[str, Any]) -> str:
    rows = []
    for name, final in _best_first(unseen["pixels_or_points"], lambda row: row["macro_f1"]):
        price = cost["points" if name == "points" else "pixels"]
        row = known["recognisers"].get(name)
        here = _score(row) if row else "not measured"
        times = [f"{price[f'{device}_ms']:.0f} ms" for device in ("cpu", "cuda")]
        cells = [final["title"], here, _score(final), f"{price['parameters'] / 1e6:.1f} million", *times]
        rows.append(_strong(cells, name == "points"))
    head = ["Recogniser", "New people and films", "A whole new collection", "Weights"]
    return _table([*head, "Processor", "Graphics card"], rows)


def _best_first(rows: dict[str, Any], score: Callable[[Any], float]) -> list[tuple[str, Any]]:
    return sorted(rows.items(), key=lambda entry: -score(entry[1]))


def _score(row: dict[str, Any]) -> str:
    return _interval(row["macro_f1"], *row["macro_f1_interval"])


def _interval(value: float, low: float, high: float) -> str:
    return f"{value:.2f} ({low:.2f} to {high:.2f})"


def _percent(share: float | None) -> str:
    return "no clips" if share is None else f"{100 * share:.0f} %"


def _strong(cells: Sequence[str], is_chosen: bool) -> list[str]:
    """What the game uses is printed bold."""
    return [f"**{cell}**" for cell in cells] if is_chosen else list(cells)


def _table(head: Sequence[str], rows: Iterable[Sequence[str]], words: Sequence[int] = (0,)) -> str:
    """Words stand on the left, numbers on the right."""
    sides = [":---" if column in words else "---:" for column in range(len(head))]
    return "\n".join(f"| {' | '.join(row)} |" for row in (head, sides, *rows))
