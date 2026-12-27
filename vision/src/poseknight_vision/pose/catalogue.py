"""Every pose model of the study by name."""

from __future__ import annotations

from collections.abc import Callable
from functools import partial

from poseknight_vision.paths import DATA
from poseknight_vision.pose.base import PoseModel
from poseknight_vision.pose.blazepose import BlazePose
from poseknight_vision.pose.movenet import MoveNet
from poseknight_vision.pose.rtmpose import RTMPose

_FOLDER = DATA / "models"

CATALOGUE: dict[str, Callable[..., PoseModel]] = {
    "blazepose-lite": partial(BlazePose, _FOLDER / "blazepose", "lite"),
    "blazepose-full": partial(BlazePose, _FOLDER / "blazepose", "full"),
    "blazepose-heavy": partial(BlazePose, _FOLDER / "blazepose", "heavy"),
    "movenet-lightning": partial(MoveNet, _FOLDER / "movenet" / "lightning.onnx"),
    "movenet-thunder": partial(MoveNet, _FOLDER / "movenet" / "thunder.onnx"),
    "rtmpose-tiny": partial(RTMPose, _FOLDER / "rtmpose" / "tiny.zip"),
    "rtmpose-small": partial(RTMPose, _FOLDER / "rtmpose" / "small.zip"),
    "rtmpose-medium": partial(RTMPose, _FOLDER / "rtmpose" / "medium.zip"),
}

# As exact as its best rivals in good light, clearly better in a dark room and with fast hands, and small
# enough for a game: see experiments 1 and 2. All movements of the study and the game itself come from it.
CHOSEN = "rtmpose-small"
