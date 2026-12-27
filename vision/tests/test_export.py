"""What leaves the study has to arrive in the game unchanged."""

import json

import numpy as np
import pytest
import torch

from poseknight_vision.export.calibration import write_calibration
from poseknight_vision.export.onnx_file import write_onnx
from poseknight_vision.export.parity import write_examples
from poseknight_vision.motion.synthetic import make_motion
from poseknight_vision.pose.runtime import Network
from poseknight_vision.recognition.network import BODIES, MotionNetwork, NetworkRecogniser
from poseknight_vision.recognition.rules import Thresholds
from poseknight_vision.recognition.trigger import TriggerSettings
from poseknight_vision.training.classroom import Graduate
from poseknight_vision.training.graduates import load_graduate, save_graduate


@pytest.mark.parametrize("body", list(BODIES))
def test_saved_networks_answer_the_same(tmp_path, body):
    graduate = Graduate(MotionNetwork(body), TriggerSettings(enter=0.8), 0.9)
    save_graduate(graduate, tmp_path / "network.pt")
    loaded = load_graduate(tmp_path / "network.pt")
    windows = np.random.default_rng(0).normal(size=(5, 21, 40)).astype(np.float32)
    np.testing.assert_allclose(
        loaded.recogniser.probabilities(windows), graduate.recogniser.probabilities(windows), atol=1e-6
    )
    assert loaded.trigger == graduate.trigger


def test_exported_network_is_one_small_file(tmp_path):
    torch.manual_seed(0)
    network = MotionNetwork()
    write_onnx(network, tmp_path / "gesture.onnx")
    assert [path.name for path in tmp_path.iterdir()] == ["gesture.onnx"]
    window = np.random.default_rng(1).normal(size=(1, 21, 40)).astype(np.float32)
    answer = Network(tmp_path / "gesture.onnx").run(window)[0]
    np.testing.assert_allclose(answer, NetworkRecogniser(network).probabilities(window), atol=1e-4)


def test_examples_contain_every_kind_of_row(tmp_path):
    path = tmp_path / "recognition.txt"
    track = make_motion(np.random.default_rng(0)).track
    write_examples(path, [track], Thresholds(), TriggerSettings(), NetworkRecogniser(MotionNetwork()))
    words = {line.split(" ")[0] for line in path.read_text(encoding="ascii").splitlines()}
    assert words >= {"thresholds", "trigger", "clip", "frame", "window", "rules", "network"}


def test_calibration_speaks_the_words_of_the_game(tmp_path):
    path = tmp_path / "calibration.json"
    write_calibration(path, TriggerSettings(enter=0.8), Thresholds(swing_speed=4.5))
    content = json.loads(path.read_text(encoding="utf-8"))
    assert content["trigger"]["enter"] == 0.8
    assert content["rules"]["swingSpeed"] == 4.5
    assert content["rules"].keys() >= {"guardForearm", "chinDistance"}
