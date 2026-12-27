"""How many real clips does the controller need, and does a first lesson with made-up movements replace some?

uv run python experiments/05_amount_of_data.py
"""

from __future__ import annotations

import argparse
from functools import partial

import torch

from poseknight_vision.data.splits import group_folds
from poseknight_vision.data.study import load_study
from poseknight_vision.evaluation.notebook import Notebook
from poseknight_vision.evaluation.scoreboard import Scoreboard
from poseknight_vision.paths import CONFIGS, DATA, write_result
from poseknight_vision.training.classroom import Classroom
from poseknight_vision.training.settings import TrainingPlan

SHARES = (0.05, 0.1, 0.25, 0.5, 1.0)
METHODS = ("real_varied", "synthetic_first")


def main() -> None:
    parser = argparse.ArgumentParser(
        description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter
    )
    parser.add_argument("--seeds", type=int, default=3)
    parser.add_argument("--device", default="cuda" if torch.cuda.is_available() else "cpu")
    options = parser.parse_args()

    plan, study = TrainingPlan.read(CONFIGS / "training.toml"), load_study()
    folds = group_folds(study.clips)
    room = Classroom(study.clips, plan.settings, options.device, study.unlabelled)
    done = Notebook(DATA / "runs" / "05", {"plan": plan.model_dump(), "clips": len(study.clips)})
    board = Scoreboard(study.groups)
    for name in METHODS:
        method = plan.methods[name]
        for share in SHARES:
            repeats = [
                done.once(f"{name}-{share}-{seed}", partial(room.examine, method, folds, seed, share))
                for seed in range(options.seeds)
            ]
            row = board.add(f"{name}-{share}", method.title, repeats, method=name, share=share)
            print(f"{name:16s} {share:4.0%} {row['macro_f1']:.3f}", flush=True)
    write_result("05_amount_of_data", {"clips": len(study.clips), "runs": board.rows()})


if __name__ == "__main__":
    main()
