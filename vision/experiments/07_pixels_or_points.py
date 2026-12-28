"""Is a video network that looks at the pixels better than a small network that reads seven body points?

The same clips, the same folds, the same judge, five decisions per second for both. The video network is S3D,
trained on Kinetics-400: once with all its blocks fixed, once with the last two trained further. The points
are read by the small network, trained in the way that won experiment 4.

What one decision costs is measured first, because that needs a computer that does nothing else. The training
takes hours. It remembers every finished run and goes on where it stopped.

    uv run python experiments/07_pixels_or_points.py
    uv run python experiments/07_pixels_or_points.py --keep-cost --only points pixels_frozen
"""

from __future__ import annotations

import argparse
import time
from functools import partial
from pathlib import Path

import cv2
import numpy as np
import torch

from poseknight_vision.data.download import download, load_sources
from poseknight_vision.data.splits import Split, group_folds
from poseknight_vision.data.study import DATASETS, FINAL_TEST, load_final_test, load_study
from poseknight_vision.evaluation.notebook import Notebook
from poseknight_vision.evaluation.reactions import Reactions, try_recogniser
from poseknight_vision.evaluation.scoreboard import Scoreboard, gather
from poseknight_vision.paths import CONFIGS, DATA, write_result
from poseknight_vision.training.classroom import Classroom
from poseknight_vision.training.settings import TrainingPlan
from poseknight_vision.video import cost
from poseknight_vision.video.frames import video_files
from poseknight_vision.video.lessons import PixelClassroom
from poseknight_vision.video.moments import Decisions, choose_trigger
from poseknight_vision.video.network import WEIGHTS, pretrained, split
from poseknight_vision.video.store import SEEN, Stored, extract

NAMES = ("points", "pixels_frozen", "pixels_fine_tuned")


def main() -> None:
    parser = argparse.ArgumentParser(
        description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter
    )
    parser.add_argument("--seeds", type=int, default=3)
    parser.add_argument("--workers", type=int, default=6, help="that read videos")
    parser.add_argument("--device", default="cuda" if torch.cuda.is_available() else "cpu")
    parser.add_argument("--keep-cost", action="store_true", help="do not measure the cost again")
    parser.add_argument("--only", nargs="+", choices=NAMES, default=NAMES, help="leave out the others")
    options = parser.parse_args()

    plan, study = TrainingPlan.read(CONFIGS / "training.toml"), load_study()
    weights = download(load_sources(CONFIGS / "sources.toml")[WEIGHTS], DATA)
    fixed, blocks = split(pretrained(weights))
    files = video_files(DATA, CONFIGS / "labels.toml")
    if not options.keep_cost:
        measure_cost(weights, files[study.clips[0].clip_id].path, options.device)

    everyone = [*study.clips, *load_final_test()]  # the final test is stored here and judged in experiment 8
    for name in (*DATASETS, FINAL_TEST):
        members = [clip for clip in everyone if clip.dataset == name]
        extract(SEEN, name, members, files, fixed, options.device, workers=options.workers)

    folds, decisions, method = group_folds(study.clips), Decisions(study.clips), plan.winner()
    stored = Stored(SEEN, DATASETS, study.clips)
    pixels = PixelClassroom(decisions, stored, blocks, plan.settings, options.device)
    points = Classroom(study.clips, plan.settings, options.device, study.unlabelled)

    def test_pixels(fine_tuned: bool, fold: Split, seed: int) -> Reactions:
        return pixels.test(pixels.teach(fold, fine_tuned, seed), fold.test)

    def test_points(fold: Split, seed: int) -> Reactions:
        recogniser = points.teach(plan.methods[method], fold, seed).recogniser
        return try_recogniser(
            recogniser, decisions, fold.test, choose_trigger(decisions, fold.validation, recogniser)
        )

    recognisers = {
        "points": ("Seven body points, small network", test_points),
        "pixels_frozen": ("Video network, all blocks fixed", partial(test_pixels, False)),
        "pixels_fine_tuned": ("Video network, last two blocks trained", partial(test_pixels, True)),
    }
    done = Notebook(
        DATA / "runs" / "07", {"plan": plan.model_dump(), "clips": len(study.clips), "method": method}
    )
    board = Scoreboard(study.groups)
    for name in options.only:
        title, test = recognisers[name]
        start = time.perf_counter()
        repeats = [
            gather(
                [
                    (fold.test, done.once(f"{name}-{seed}-{fold.fold}", partial(test, fold, seed)))
                    for fold in folds
                ]
            )
            for seed in range(options.seeds)
        ]
        row = board.add(name, title, repeats)
        print(f"{name:18s} {row['macro_f1']:.3f}  ({time.perf_counter() - start:.0f} s)", flush=True)

    sizes = {"clips": len(study.clips), "decisions": len(decisions.windows)}
    write_result("07_pixels_or_points", {**sizes, "method": method, "recognisers": board.rows()})


def measure_cost(weights: Path, video: Path, device: str) -> None:
    """What one decision costs each way, from the pictures to the answer."""
    usual_threads, picture = torch.get_num_threads(), example_picture(video)
    devices = ["cpu", "cuda"] if device == "cuda" else ["cpu"]
    torch.set_num_threads(cost.THREADS)
    write_result(
        "07_cost",
        {
            "points": cost.points_cost(picture, SEEN, devices),
            "pixels": cost.video_cost(pretrained(weights), picture, SEEN, devices),
            "processor_threads": cost.THREADS,
            "graphics_card": torch.cuda.get_device_name() if device == "cuda" else None,
        },
    )
    torch.set_num_threads(usual_threads)
    torch.cuda.empty_cache()


def example_picture(video: Path) -> np.ndarray:
    """One picture of a video, only kept in memory, so that the pose network has a person to find."""
    capture = cv2.VideoCapture(str(video))
    there, frame = capture.read()
    capture.release()
    if not there:
        raise OSError(f"cannot read {video}")
    return cv2.cvtColor(frame, cv2.COLOR_BGR2RGB)


if __name__ == "__main__":
    main()
