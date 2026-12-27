"""Put the winner into the game, together with the examples that prove both sides compute the same.

The kind of training is chosen by experiment 4, and among its networks the one with the best validation score
is taken. The final test has no say in this. The two ready-made networks, which find the body points and the
silhouette of the player, go into the game as well.

    uv run python experiments/09_export_to_game.py
"""

from __future__ import annotations

import shutil
from dataclasses import asdict

import numpy as np

from poseknight_vision.export.calibration import write_calibration
from poseknight_vision.export.onnx_file import write_onnx
from poseknight_vision.export.parity import write_examples
from poseknight_vision.export.ready_made import write_pose_network, write_silhouette_network
from poseknight_vision.motion.synthetic import make_motion
from poseknight_vision.motion.synthetic.scripts import ACTIONS
from poseknight_vision.paths import CONFIGS, DATA, MODELS, PROJECT, read_result, write_result
from poseknight_vision.pose.rtmpose import unpacked
from poseknight_vision.recognition.rules import Thresholds
from poseknight_vision.training.graduates import NETWORKS, load_graduate
from poseknight_vision.training.settings import TrainingPlan

GAME = PROJECT.parent / "game" / "Assets" / "_PoseKnight"
NETWORK = "gesture.onnx"


def main() -> None:
    plan = TrainingPlan.read(CONFIGS / "training.toml")
    best = plan.winner()
    candidates = [load_graduate(path) for path in sorted(NETWORKS.glob(f"{best}-*.pt"))]
    graduate = max(candidates, key=lambda candidate: candidate.validation_f1)

    write_onnx(graduate.network, MODELS / NETWORK)
    (GAME / "NeuralNetworks").mkdir(exist_ok=True)
    shutil.copyfile(MODELS / NETWORK, GAME / "NeuralNetworks" / NETWORK)
    ready_made = DATA / "models"
    write_pose_network(unpacked(ready_made / "rtmpose" / "small.zip"), GAME / "NeuralNetworks" / "pose.onnx")
    write_silhouette_network(
        ready_made / "silhouette" / "selfie.onnx", GAME / "NeuralNetworks" / "silhouette.onnx"
    )

    thresholds = Thresholds(**read_result("08_final_test")["recognisers"]["rules"]["thresholds"])
    write_calibration(GAME / "NeuralNetworks" / "calibration.json", graduate.trigger, thresholds)

    # Made-up movements, because people from the datasets do not belong into this repository.
    rng = np.random.default_rng(7)
    movements = [make_motion(rng, script, movements=2).track for script in (*ACTIONS, None)]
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
            "title": plan.methods[best].title,
            "validation_f1": graduate.validation_f1,
            "weights": graduate.network.parameter_count,
            "kilobytes": round((MODELS / NETWORK).stat().st_size / 1024),
            "trigger": asdict(graduate.trigger),
            "rules": asdict(thresholds),
        },
    )


if __name__ == "__main__":
    main()
