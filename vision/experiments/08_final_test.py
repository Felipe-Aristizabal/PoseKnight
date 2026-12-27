"""How do the recognisers do on videos from a dataset that nobody touched before?

Every kind of training gets all clips of the study. The test clips are web videos of the UCF101 dataset. They
were used for nothing else: not for training, not for choosing a method, not for tuning a threshold.

The second table asks the question of experiment 7 again, pixels or points, with five decisions per second.
There the recognisers had learned from the same kind of video, here everything is new to them.

    uv run python experiments/08_final_test.py
"""

from __future__ import annotations

import argparse
from dataclasses import asdict
from functools import partial

import numpy as np
import torch

from poseknight_vision.data.download import load_sources
from poseknight_vision.data.splits import Split, group_folds
from poseknight_vision.data.study import DATASETS, FINAL_TEST, Study, load_final_test, load_study
from poseknight_vision.data.tracks import Clip
from poseknight_vision.evaluation.notebook import Notebook
from poseknight_vision.evaluation.reactions import ClipWindows, Reactions, react, try_recogniser
from poseknight_vision.evaluation.scoreboard import Scoreboard
from poseknight_vision.paths import CONFIGS, DATA, write_result
from poseknight_vision.recognition.rules import RuleRecogniser
from poseknight_vision.training.classroom import Classroom
from poseknight_vision.training.graduates import NETWORKS, load_graduate, save_graduate
from poseknight_vision.training.rule_search import search_thresholds
from poseknight_vision.training.settings import TrainingPlan
from poseknight_vision.video.lessons import PixelClassroom
from poseknight_vision.video.moments import Decisions, choose_trigger
from poseknight_vision.video.network import WEIGHTS, pretrained, split
from poseknight_vision.video.store import SEEN, Stored

RULE_TRIES = 400


def main() -> None:
    parser = argparse.ArgumentParser(
        description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter
    )
    parser.add_argument("--seeds", type=int, default=3)
    parser.add_argument("--device", default="cuda" if torch.cuda.is_available() else "cpu")
    options = parser.parse_args()

    plan, study, unseen = TrainingPlan.read(CONFIGS / "training.toml"), load_study(), load_final_test()
    fold = group_folds(study.clips)[0]
    everything = Split(0, np.concatenate([fold.train, fold.validation]), fold.test, np.array([], dtype=int))
    common = (plan, study, unseen, everything, options.seeds, options.device)
    write_result(
        "08_final_test",
        {
            "clips": len(unseen),
            "recognisers": kinds_of_training(*common),
            "pixels_or_points": pixels_or_points(*common),
        },
    )


def kinds_of_training(
    plan: TrainingPlan, study: Study, unseen: list[Clip], everything: Split, seeds: int, device: str
) -> dict:
    room = Classroom(study.clips, plan.settings, device, study.unlabelled)
    videos, clips = ClipWindows(unseen), np.arange(len(unseen))
    board = Scoreboard([clip.group for clip in unseen])
    thresholds = search_thresholds(room.data, np.arange(len(study.clips)), RULE_TRIES, seed=0)
    rules = try_recogniser(RuleRecogniser(thresholds), videos, clips)
    report("rules", board.add("rules", RuleRecogniser.name, [rules], thresholds=asdict(thresholds)))
    for name, method in plan.methods.items():
        repeats = []
        for seed in range(seeds):
            graduate = room.teach(method, everything, seed)
            save_graduate(graduate, NETWORKS / f"{name}-{seed}.pt")
            repeats.append(try_recogniser(graduate.recogniser, videos, clips, graduate.trigger))
        report(name, board.add(name, method.title, repeats))
    return board.rows()


def pixels_or_points(
    plan: TrainingPlan, study: Study, unseen: list[Clip], everything: Split, seeds: int, device: str
) -> dict:
    known, videos, clips = Decisions(study.clips), Decisions(unseen), np.arange(len(unseen))
    _, blocks = split(pretrained(DATA / load_sources(CONFIGS / "sources.toml")[WEIGHTS].file))
    room = PixelClassroom(known, Stored(SEEN, DATASETS, study.clips), blocks, plan.settings, device)
    films = Stored(SEEN, (FINAL_TEST,), unseen)

    def points(seed: int) -> Reactions:
        recogniser = load_graduate(NETWORKS / f"{plan.winner()}-{seed}.pt").recogniser
        trigger = choose_trigger(known, everything.validation, recogniser)
        return try_recogniser(recogniser, videos, clips, trigger)

    def pixels(fine_tuned: bool, seed: int) -> Reactions:
        graduate = room.teach(everything, fine_tuned, seed)
        return react(videos, clips, room.ask(graduate, np.arange(len(films)), films), graduate.trigger)

    done = Notebook(
        DATA / "runs" / "08", {"plan": plan.model_dump(), "clips": [len(known.clips), len(clips)]}
    )
    board = Scoreboard([clip.group for clip in unseen])
    for name, title, test in (
        ("points", "Seven body points, small network", points),
        ("pixels_frozen", "Video network, all blocks fixed", partial(pixels, False)),
        ("pixels_fine_tuned", "Video network, last two blocks trained", partial(pixels, True)),
    ):
        repeats = [done.once(f"{name}-{seed}", partial(test, seed)) for seed in range(seeds)]
        report(name, board.add(name, title, repeats))
    return board.rows()


def report(name: str, row: dict) -> None:
    print(f"{name:18s} {row['macro_f1']:.3f}", flush=True)


if __name__ == "__main__":
    main()
