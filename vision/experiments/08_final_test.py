"""How do the recognisers do on videos from a dataset that nobody touched before?

Every kind of training gets all clips of the study. The test clips are web videos of the UCF101 dataset. They
were used for nothing else: not for training, not for choosing a method, not for tuning a threshold.

    uv run python experiments/08_final_test.py
"""

from __future__ import annotations

import argparse
from dataclasses import asdict

import numpy as np
import torch

from poseknight_vision.data.splits import Split, group_folds
from poseknight_vision.data.study import load_final_test, load_study
from poseknight_vision.evaluation.reactions import ClipWindows, react, try_recogniser
from poseknight_vision.evaluation.scoreboard import Scoreboard
from poseknight_vision.paths import CONFIGS, DATA, write_result
from poseknight_vision.recognition.rules import RuleRecogniser
from poseknight_vision.training.classroom import Classroom
from poseknight_vision.training.graduates import save_graduate
from poseknight_vision.training.rule_search import search_thresholds
from poseknight_vision.training.settings import TrainingPlan

RULE_TRIES = 400


def main() -> None:
    parser = argparse.ArgumentParser(
        description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter
    )
    parser.add_argument("--seeds", type=int, default=3)
    parser.add_argument("--device", default="cuda" if torch.cuda.is_available() else "cpu")
    options = parser.parse_args()

    plan, study = TrainingPlan.read(CONFIGS / "training.toml"), load_study()
    fold = group_folds(study.clips)[0]
    everything = Split(0, np.concatenate([fold.train, fold.validation]), fold.test, np.array([], dtype=int))
    room = Classroom(study.clips, plan.settings, options.device, study.unlabelled)

    unseen = ClipWindows(load_final_test())
    clips = np.arange(len(unseen.clips))
    board = Scoreboard([clip.group for clip in unseen.clips])

    thresholds = search_thresholds(room.data, np.arange(len(study.clips)), RULE_TRIES, seed=0)
    rules = try_recogniser(RuleRecogniser(thresholds), unseen, clips)
    board.add("rules", RuleRecogniser.name, [rules], thresholds=asdict(thresholds))

    for name, method in plan.methods.items():
        repeats = []
        for seed in range(options.seeds):
            graduate = room.teach(method, everything, seed)
            save_graduate(graduate, DATA / "networks" / f"{name}-{seed}.pt")
            repeats.append(
                react(unseen, clips, graduate.recogniser.probabilities(unseen.windows), graduate.trigger)
            )
        row = board.add(name, method.title, repeats)
        print(f"{name:16s} {row['macro_f1']:.3f}", flush=True)
    write_result("08_final_test", {"clips": len(clips), "recognisers": board.rows()})


if __name__ == "__main__":
    main()
