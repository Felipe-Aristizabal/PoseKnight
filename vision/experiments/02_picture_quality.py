"""What do a dark room, fast hands, compression and a cheap webcam do to the pose models?

The same pictures as in experiment 1, damaged in four ways and three strengths each.

    uv run python experiments/02_picture_quality.py
"""

from __future__ import annotations

import argparse
from concurrent.futures import ProcessPoolExecutor
from functools import partial
from itertools import product

import numpy as np

from poseknight_vision.data.coco import PictureArchive, Portrait, find_portraits
from poseknight_vision.evaluation.damage import DAMAGES
from poseknight_vision.evaluation.joints import joint_similarity, mean_with_interval
from poseknight_vision.paths import DATA, write_result
from poseknight_vision.pose.catalogue import CATALOGUE
from poseknight_vision.pose.runtime import limit_threads

PICTURES = DATA / "datasets" / "coco" / "val2017.zip"
ANNOTATIONS = DATA / "datasets" / "coco" / "annotations_trainval2017.zip"
MODELS = ["blazepose-lite", "blazepose-full", "movenet-thunder", "rtmpose-small"]

Case = tuple[str, str | None, int]  # model, kind of damage, strength


def measure(case: Case, portraits: list[Portrait]) -> tuple[float, float, float]:
    name, damage, strength = case
    model, pictures = CATALOGUE[name](), PictureArchive(PICTURES)
    scores = []
    for number, portrait in enumerate(portraits):
        picture = pictures.read(portrait.file)
        if damage:
            spoil, levels = DAMAGES[damage]
            picture = spoil(picture, levels[strength], np.random.default_rng(number))
        model.reset()
        model.read(picture)
        reading = model.read(picture)
        similarity = joint_similarity(reading.joints if reading else None, portrait.joints, portrait.area)
        scores.append(similarity[portrait.labelled].mean())
    return mean_with_interval(np.array(scores))


def main() -> None:
    parser = argparse.ArgumentParser(
        description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter
    )
    parser.add_argument("--workers", type=int, default=6)
    options = parser.parse_args()

    portraits = find_portraits(ANNOTATIONS)
    cases: list[Case] = [(model, None, 0) for model in MODELS]
    cases += list(product(MODELS, DAMAGES, range(3)))
    with ProcessPoolExecutor(options.workers, initializer=limit_threads, initargs=(1,)) as pool:
        scores = dict(zip(cases, pool.map(partial(measure, portraits=portraits), cases), strict=True))

    write_result(
        "02_picture_quality",
        {
            "pictures": len(portraits),
            "levels": {damage: levels for damage, (_, levels) in DAMAGES.items()},
            "models": {
                model: {
                    "clean": scores[model, None, 0],
                    **{
                        damage: [scores[model, damage, strength] for strength in range(3)]
                        for damage in DAMAGES
                    },
                }
                for model in MODELS
            },
        },
    )


if __name__ == "__main__":
    main()
