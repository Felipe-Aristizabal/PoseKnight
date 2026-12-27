"""Turn the videos of three datasets into movements of seven body points.

This is the slow part that everything after it builds on, so it runs once and stores its result outside the
repository. Only the numbers of clips are kept as a result.

    uv run python experiments/03_movements.py --datasets utd_mhad hmdb51 ucf101
"""

from __future__ import annotations

import argparse
import time
import tomllib
from collections import Counter
from collections.abc import Callable
from pathlib import Path

import numpy as np

from poseknight_vision.data import clips, tracks
from poseknight_vision.data.clips import ClipFile, LabelTable
from poseknight_vision.data.remote_zip import extract_members
from poseknight_vision.data.unpack import unpack_hmdb51, unzip
from poseknight_vision.domain.actions import Action
from poseknight_vision.paths import CONFIGS, DATA, RESULTS, read_result, write_result
from poseknight_vision.pose.catalogue import CATALOGUE

VIDEOS = DATA / "datasets"
LABELS = CONFIGS / "labels.toml"

Listing = tuple[list[ClipFile], list[ClipFile]]  # with labels, and without


def utd_mhad() -> Listing:
    folder = unzip(VIDEOS / "utd_mhad" / "data_001.zip", VIDEOS / "utd_mhad" / "videos")
    table = LabelTable.read(LABELS, "utd_mhad")
    others = LabelTable.without_meaning({f"a{n}" for n in range(1, 28)} - table.actions.keys())
    return clips.utd_mhad(folder, table), clips.utd_mhad(folder, others)


def hmdb51() -> Listing:
    folder = unpack_hmdb51(VIDEOS / "hmdb51" / "hmdb51_org.rar", VIDEOS / "hmdb51" / "videos")
    table = LabelTable.read(LABELS, "hmdb51")
    names = {part.name for part in folder.iterdir() if part.is_dir()}
    return clips.hmdb51(folder, table), clips.hmdb51(
        folder, LabelTable.without_meaning(names - table.actions.keys())
    )


def ucf101() -> Listing:
    """All clips of the two actions, and two clips per film of everything else."""
    table = LabelTable.read(LABELS, "ucf101")
    source = tomllib.loads((CONFIGS / "sources.toml").read_text(encoding="utf-8"))["ucf101"]

    def is_wanted(name: str) -> bool:
        match = clips.UCF101.fullmatch(Path(name).stem)
        if not match or match["label"] not in table.actions:
            return False
        return table.actions[match["label"]] is not Action.IDLE or int(match["clip"]) <= 2

    folder = VIDEOS / "ucf101" / "videos"
    extract_members(source["url"], source["size"], is_wanted, folder)
    return clips.ucf101(folder, table), []


DATASETS: dict[str, Callable[[], Listing]] = {"utd_mhad": utd_mhad, "hmdb51": hmdb51, "ucf101": ucf101}


def describe(found: list[tracks.Clip], files: list[ClipFile]) -> dict[str, object]:
    return {
        "videos": len(files),
        "usable": len(found),
        "people_or_films": len({clip.group for clip in found}),
        "per_action": {
            action.name.lower(): count for action, count in sorted(Counter(c.action for c in found).items())
        },
        "lookalikes": sum(clip.lookalike for clip in found),
        "minutes": sum(clip.track.duration for clip in found) / 60,
        "frames_with_person": float(np.mean([clip.found for clip in found])),
    }


def main() -> None:
    parser = argparse.ArgumentParser(
        description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter
    )
    parser.add_argument("--datasets", nargs="+", choices=list(DATASETS), default=list(DATASETS))
    parser.add_argument("--pose", choices=list(CATALOGUE), default="blazepose-full")
    parser.add_argument("--workers", type=int, default=10)
    options = parser.parse_args()

    name = "03_movements"
    result = read_result(name) if (RESULTS / f"{name}.json").exists() else {}
    for dataset in options.datasets:
        labelled, unlabelled = DATASETS[dataset]()
        for files, suffix in ((labelled, ""), (unlabelled, "_unlabelled")):
            if not files:
                continue
            start = time.perf_counter()
            found = tracks.follow_all(files, CATALOGUE[options.pose], options.workers)
            tracks.save(found, tracks.store(options.pose, dataset + suffix))
            seconds = time.perf_counter() - start
            print(f"{dataset}{suffix}: {len(found)} of {len(files)} clips in {seconds:.0f} s")
            if not suffix:
                result[dataset] = describe(found, files)
    write_result(name, result)


if __name__ == "__main__":
    main()
