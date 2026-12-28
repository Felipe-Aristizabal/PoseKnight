"""Which moves does the winner miss, and what do they have in common?

Nothing is trained here. The reactions to the known collections were remembered by experiment 4, the networks
for the new collection by experiment 8.

    uv run python experiments/10_mistakes.py
"""

from __future__ import annotations

import argparse

import numpy as np

from poseknight_vision.data.study import load_final_test, load_study
from poseknight_vision.domain.actions import Action
from poseknight_vision.evaluation.mistakes import by_class, by_sight
from poseknight_vision.evaluation.notebook import Notebook
from poseknight_vision.evaluation.reactions import ClipWindows, Reactions, try_recogniser
from poseknight_vision.paths import CONFIGS, DATA, write_result
from poseknight_vision.training.graduates import NETWORKS, load_graduate
from poseknight_vision.training.settings import TrainingPlan

FILMS = "hmdb51"


def main() -> None:
    parser = argparse.ArgumentParser(
        description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter
    )
    parser.add_argument("--seeds", type=int, default=3)
    options = parser.parse_args()

    plan, study, unseen = TrainingPlan.read(CONFIGS / "training.toml"), load_study(), load_final_test()
    winner = plan.winner()
    remembered = Notebook(DATA / "runs" / "04", {"plan": plan.model_dump(), "clips": len(study.clips)})
    known = np.stack([remembered.once(f"{winner}-{seed}", _missing).first for seed in range(options.seeds)])

    videos, everything = ClipWindows(unseen), np.arange(len(unseen))
    networks = [load_graduate(NETWORKS / f"{winner}-{seed}.pt") for seed in range(options.seeds)]
    new = np.stack([try_recogniser(n.recogniser, videos, everything, n.trigger).first for n in networks])

    in_films = np.array([clip.dataset == FILMS for clip in study.clips])
    films = [clip for clip in study.clips if clip.dataset == FILMS]
    write_result(
        "10_mistakes",
        {
            "method": winner,
            "classes": by_class(study.clips, known) + by_class(unseen, new),
            "swings_in_films": by_sight(films, known[:, in_films], Action.SLASH),
            "bows_in_films": by_sight(films, known[:, in_films], Action.SHOOT),
        },
    )


def _missing() -> Reactions:
    raise SystemExit("run experiments/04_training_methods.py first")


if __name__ == "__main__":
    main()
