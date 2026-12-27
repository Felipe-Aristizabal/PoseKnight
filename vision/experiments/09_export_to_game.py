"""Put the winner into the game, together with the examples that prove both sides compute the same.

The kind of training is chosen by experiment 4, and among its networks the one with the best validation score
is taken. The final test has no say in this.

    uv run python experiments/09_export_to_game.py
"""

from __future__ import annotations

import shutil
from dataclasses import asdict

import numpy as np

from poseknight_vision.export.onnx_file import write_onnx
from poseknight_vision.export.parity import write_examples
from poseknight_vision.motion.synthetic import make_motion
from poseknight_vision.motion.synthetic.scripts import ACTIONS
from poseknight_vision.paths import CONFIGS, DATA, MODELS, PROJECT, read_result, write_result
from poseknight_vision.recognition.rules import Thresholds
from poseknight_vision.training.graduates import load_graduate
from poseknight_vision.training.settings import TrainingPlan

GAME = PROJECT.parent / "game" / "Assets" / "PoseKnight"
NETWORK = "gesture.onnx"


def main() -> None:
    methods = TrainingPlan.read(CONFIGS / "training.toml").methods
    scores = read_result("04_training_methods")["recognisers"]
    best = max(methods, key=lambda name: scores[name]["macro_f1"])
    candidates = [load_graduate(path) for path in sorted((DATA / "networks").glob(f"{best}-*.pt"))]
    graduate = max(candidates, key=lambda candidate: candidate.validation_f1)

    write_onnx(graduate.network, MODELS / NETWORK)
    (GAME / "Models").mkdir(exist_ok=True)
    shutil.copyfile(MODELS / NETWORK, GAME / "Models" / NETWORK)

    # Made-up movements, because people from the datasets do not belong into this repository.
    rng = np.random.default_rng(7)
    movements = [make_motion(rng, script, movements=2).track for script in (*ACTIONS, None)]
    thresholds = Thresholds(**read_result("08_final_test")["recognisers"]["rules"]["thresholds"])
    write_examples(
        GAME / "Tests" / "EditMode" / "Fixtures" / "recognition.txt",
        movements,
        thresholds,
        graduate.trigger,
        graduate.recogniser,
    )
    write_result(
        "09_in_the_game",
        {
            "method": best,
            "title": methods[best].title,
            "validation_f1": graduate.validation_f1,
            "weights": graduate.network.parameter_count,
            "kilobytes": round((MODELS / NETWORK).stat().st_size / 1024),
            "trigger": asdict(graduate.trigger),
            "rules": asdict(thresholds),
        },
    )


if __name__ == "__main__":
    main()
