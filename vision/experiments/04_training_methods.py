"""Which kind of training makes the best controller?

Six ways to train the same small network, and the hand-written rules as the baseline, on the same clips. Five
folds, so that every clip is tested once by a recogniser that has never seen that person or film. Everything
is repeated from several random starting points.

    uv run python experiments/04_training_methods.py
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
from poseknight_vision.evaluation.reactions import Reactions, try_recogniser
from poseknight_vision.evaluation.scoreboard import Scoreboard, gather
from poseknight_vision.paths import CONFIGS, DATA, write_result
from poseknight_vision.recognition.rules import RuleRecogniser
from poseknight_vision.training.classroom import Classroom
from poseknight_vision.training.rule_search import search_thresholds
from poseknight_vision.training.settings import TrainingPlan

RULE_TRIES = 200


def main() -> None:
    plan = TrainingPlan.read(CONFIGS / "training.toml")
    everything = ["rules", *plan.methods]
    parser = argparse.ArgumentParser(
        description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter
    )
    parser.add_argument("--methods", nargs="+", default=everything, choices=everything)
    parser.add_argument("--seeds", type=int, default=3)
    parser.add_argument("--device", default="cuda" if torch.cuda.is_available() else "cpu")
    options = parser.parse_args()

    study = load_study()
    folds = group_folds(study.clips)
    room = Classroom(study.clips, plan.settings, options.device, study.unlabelled)
    done = Notebook(DATA / "runs" / "04", {"plan": plan.model_dump(), "clips": len(study.clips)})
    board = Scoreboard(study.groups)

    def rules(seed: int) -> Reactions:
        parts = []
        for split in folds:
            known = np.concatenate([split.train, split.validation])
            thresholds = search_thresholds(room.data, known, RULE_TRIES, seed)
            parts.append((split.test, try_recogniser(RuleRecogniser(thresholds), room.data, split.test)))
        return gather(parts)

    for name in options.methods:
        start = time.perf_counter()
        if name == "rules":
            title, examine = RuleRecogniser.name, rules
        else:
            title, examine = plan.methods[name].title, partial(room.examine, plan.methods[name], folds)
        repeats = [done.once(f"{name}-{seed}", partial(examine, seed)) for seed in range(options.seeds)]
        row = board.add(name, title, repeats)
        print(f"{name:16s} {row['macro_f1']:.3f}  ({time.perf_counter() - start:.0f} s)", flush=True)

    if set(options.methods) == set(everything):  # a part of them says nothing about which one is best
        clips = {"clips": len(study.clips), "people_or_films": len(set(study.groups)), "seeds": options.seeds}
        write_result("04_training_methods", {**clips, "recognisers": board.rows()})


if __name__ == "__main__":
    main()
