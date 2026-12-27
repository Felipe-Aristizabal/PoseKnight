"""The ready-made networks answer in the game exactly as they do in the study."""

import numpy as np
import onnx
import pytest

from poseknight_vision.export.ready_made import write_pose_network, write_silhouette_network
from poseknight_vision.paths import DATA
from poseknight_vision.pose.rtmpose import HEIGHT, MEAN, SPREAD, WIDTH, unpacked
from poseknight_vision.pose.runtime import Network

POSE = DATA / "models" / "rtmpose" / "small.zip"
SILHOUETTE = DATA / "models" / "silhouette" / "selfie.onnx"

pytestmark = [
    pytest.mark.data,
    pytest.mark.skipif(not (POSE.exists() and SILHOUETTE.exists()), reason="the models are not downloaded"),
]


def cloudy_picture(height: int, width: int) -> np.ndarray:
    """Large soft spots, so that the network has something to look at."""
    spots = np.random.default_rng(3).random((1, 3, height // 32, width // 32), dtype=np.float32)
    return spots.repeat(32, axis=2).repeat(32, axis=3)


def test_points_are_the_peaks_of_the_original_network(tmp_path):
    source = unpacked(POSE)
    write_pose_network(source, tmp_path / "pose.onnx")
    picture = cloudy_picture(HEIGHT, WIDTH)
    points = Network(tmp_path / "pose.onnx").run(picture)[0][0]

    prepared = (picture * 255 - MEAN.reshape(1, 3, 1, 1)) / SPREAD.reshape(1, 3, 1, 1)
    across, down = (answer[0] for answer in Network(source).run(prepared)[:2])
    np.testing.assert_allclose(points[:, 0], across.argmax(1) / across.shape[1], atol=1e-6)
    np.testing.assert_allclose(points[:, 1], down.argmax(1) / down.shape[1], atol=1e-6)
    lower = np.minimum(across.max(1), down.max(1))
    np.testing.assert_allclose(points[:, 2], lower.clip(0, 1), atol=1e-3)


def test_silhouette_is_the_same(tmp_path):
    write_silhouette_network(SILHOUETTE, tmp_path / "silhouette.onnx")
    picture = cloudy_picture(256, 256)
    answer = Network(tmp_path / "silhouette.onnx").run(picture)[0]
    np.testing.assert_allclose(answer, Network(SILHOUETTE).run(picture)[0], atol=1e-4)
    assert answer.shape == (1, 1, 256, 256)


def test_files_say_who_made_them_and_what_changed(tmp_path):
    write_silhouette_network(SILHOUETTE, tmp_path / "silhouette.onnx")
    notes = {entry.key: entry.value for entry in onnx.load(tmp_path / "silhouette.onnx").metadata_props}
    assert notes["licence"] == "Apache-2.0"
    assert notes["author"] and notes["changes"] and notes["home"].startswith("https://")


def test_nothing_is_said_that_the_standard_says_already(tmp_path):
    """Unity would warn about it, and the game has to start without a single warning."""
    write_pose_network(unpacked(POSE), tmp_path / "pose.onnx")
    pools = [node for node in onnx.load(tmp_path / "pose.onnx").graph.node if node.op_type == "MaxPool"]
    assert pools
    assert not [setting.name for node in pools for setting in node.attribute if setting.name == "ceil_mode"]


def test_every_clip_has_both_limits(tmp_path):
    """Unity calculates nonsense on the graphics card if a network has Clips with and without upper limit."""
    write_pose_network(unpacked(POSE), tmp_path / "pose.onnx")
    clips = [node for node in onnx.load(tmp_path / "pose.onnx").graph.node if node.op_type == "Clip"]
    assert clips
    assert all(len(node.input) == 3 and all(node.input) for node in clips)
