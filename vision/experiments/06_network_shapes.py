"""Does the shape of the network matter as much as the way it is trained?

Three small networks that only look back in time, trained in the way that won experiment 4.

    uv run python experiments/06_network_shapes.py
"""

from __future__ import annotations

import argparse
import time
from functools import partial

import numpy as np
import torch

from poseknight_vision.data.splits import group_folds
from poseknight_vision.data.study import load_study
from poseknight_vision.evaluation.notebook import Notebook
from poseknight_vision.evaluation.scoreboard import Scoreboard
from poseknight_vision.motion.window import CHANNELS, SAMPLES
from poseknight_vision.paths import CONFIGS, DATA, read_result, write_result
from poseknight_vision.recognition.network import BODIES, MotionNetwork, NetworkRecogniser
from poseknight_vision.training.classroom import Classroom
from poseknight_vision.training.settings import TrainingPlan


def milliseconds(body: str, rounds: int = 300) -> float:
    """For one decision on the processor, as in the game."""
    recogniser = NetworkRecogniser(MotionNetwork(body))
    window, times = np.zeros((1, CHANNELS, SAMPLES), dtype=np.float32), []
    for _ in range(rounds):
        start = time.perf_counter()
        recogniser.probabilities(window)
        times.append(1000 * (time.perf_counter() - start))
    return float(np.median(times))


def main() -> None:
    parser = argparse.ArgumentParser(
        description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter
    )
    parser.add_argument("--seeds", type=int, default=3)
    parser.add_argument("--device", default="cuda" if torch.cuda.is_available() else "cpu")
    options = parser.parse_args()

    plan, study = TrainingPlan.read(CONFIGS / "training.toml"), load_study()
    recognisers = read_result("04_training_methods")["recognisers"]
    best = max(plan.methods, key=lambda name: recognisers[name]["macro_f1"])
    folds, board = group_folds(study.clips), Scoreboard(study.groups)
    done = Notebook(
        DATA / "runs" / "06", {"plan": plan.model_dump(), "clips": len(study.clips), "best": best}
    )
    for body in BODIES:
        room = Classroom(study.clips, plan.settings, options.device, study.unlabelled, body)
        repeats = [
            done.once(f"{body}-{seed}", partial(room.examine, plan.methods[best], folds, seed))
            for seed in range(options.seeds)
        ]
        row = board.add(
            body,
            BODIES[body].title,
            repeats,
            weights=MotionNetwork(body).parameter_count,
            cpu_ms=milliseconds(body),
        )
        print(f"{body:12s} {row['macro_f1']:.3f}", flush=True)
    write_result("06_network_shapes", {"method": best, "networks": board.rows()})


if __name__ == "__main__":
    main()
