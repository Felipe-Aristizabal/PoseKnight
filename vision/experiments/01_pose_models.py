"""Which ready-made pose model sees a player's arms best, and what does it cost?

Every model gets two looks at each picture. The first has to find the person, the second may use what the
first one found. In the game, every frame after the first is such a second look.

    uv run python experiments/01_pose_models.py
"""

from __future__ import annotations

import argparse
import time
from concurrent.futures import ProcessPoolExecutor
from functools import partial
from typing import Any

import cv2
import numpy as np

from poseknight_vision.data.coco import PictureArchive, Portrait, find_portraits
from poseknight_vision.domain.skeleton import Joint
from poseknight_vision.evaluation.joints import joint_similarity, mean_with_interval
from poseknight_vision.paths import DATA, write_result
from poseknight_vision.pose.catalogue import CATALOGUE
from poseknight_vision.pose.runtime import limit_threads

PICTURES = DATA / "datasets" / "coco" / "val2017.zip"
ANNOTATIONS = DATA / "datasets" / "coco" / "annotations_trainval2017.zip"
WRISTS = [Joint.LEFT_WRIST, Joint.RIGHT_WRIST]


def measure_accuracy(name: str, portraits: list[Portrait]) -> dict[str, Any]:
    model, pictures = CATALOGUE[name](), PictureArchive(PICTURES)
    all_joints, wrists, found = [], [], 0
    for portrait in portraits:
        picture = pictures.read(portrait.file)
        model.reset()
        model.read(picture)
        reading = model.read(picture)
        found += reading is not None
        similarity = joint_similarity(reading.joints if reading else None, portrait.joints, portrait.area)
        all_joints.append(similarity[portrait.labelled].mean())
        if portrait.labelled[WRISTS].any():
            wrists.append(similarity[WRISTS][portrait.labelled[WRISTS]].mean())
    return {
        "title": model.name,
        "joint_similarity": mean_with_interval(np.array(all_joints)),
        "wrist_similarity": mean_with_interval(np.array(wrists)),
        "found": found / len(portraits),
    }


def measure_speed(name: str, picture: np.ndarray, device: str, rounds: int = 120) -> dict[str, float]:
    """Milliseconds for one webcam frame while following a player, from pixels to joints."""
    model = CATALOGUE[name](device=device)
    times = []
    for _ in range(rounds):
        start = time.perf_counter()
        model.read(picture)
        times.append(1000 * (time.perf_counter() - start))
    settled = np.array(times[rounds // 6 :])
    return {"median_ms": float(np.median(settled)), "p95_ms": float(np.quantile(settled, 0.95))}


def main() -> None:
    parser = argparse.ArgumentParser(
        description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter
    )
    parser.add_argument("--models", nargs="*", default=list(CATALOGUE), choices=list(CATALOGUE))
    parser.add_argument("--workers", type=int, default=4)
    parser.add_argument("--no-gpu", action="store_true")
    options = parser.parse_args()

    portraits = find_portraits(ANNOTATIONS)
    print(f"{len(portraits)} pictures of one person")
    with ProcessPoolExecutor(options.workers, initializer=limit_threads, initargs=(1,)) as pool:
        accuracy = pool.map(partial(measure_accuracy, portraits=portraits), options.models)
        rows = dict(zip(options.models, accuracy, strict=True))

    frame = cv2.resize(PictureArchive(PICTURES).read(portraits[0].file), (640, 480))
    for name, row in rows.items():
        row["cpu"] = measure_speed(name, frame, "cpu")
        row["gpu"] = None if options.no_gpu else measure_speed(name, frame, "cuda")
        print(name, row)
    write_result("01_pose_models", {"pictures": len(portraits), "models": rows})


if __name__ == "__main__":
    main()
