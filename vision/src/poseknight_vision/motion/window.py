"""The input of every recogniser: the last 1.3 seconds of movement, independent of camera and body size.

The game computes the same window in C# (``MotionWindow.cs``). ``tests/test_parity.py`` writes the numbers
that the C# tests compare themselves with, so training and playing can never drift apart.
"""

from __future__ import annotations

import numpy as np

from poseknight_vision.domain.skeleton import JOINT_COUNT, Joint
from poseknight_vision.domain.track import PoseTrack

SAMPLES = 40
RATE_HZ = 30.0
CHANNELS = 3 * JOINT_COUNT

# A person who turns sideways, like an archer, has almost no visible shoulder width. The distance from nose
# to shoulders hardly changes then, and is about 1/1.4 of the shoulder width of a person facing the camera.
NOSE_TO_SHOULDER_WIDTH = 1.4
SMALLEST_SCALE = 1e-3


def sample_times(newest: float) -> np.ndarray:
    """The 40 moments, 1/30 s apart, that end at ``newest``."""
    return newest - np.arange(SAMPLES - 1, -1, -1) / RATE_HZ


def resample(track: PoseTrack, moments: np.ndarray) -> tuple[np.ndarray, np.ndarray]:
    """Joints and visibility at the given moments. Outside the recording, its first or last frame holds."""
    upper = np.clip(np.searchsorted(track.times, moments, side="left"), 0, len(track.times) - 1)
    lower = np.maximum(upper - 1, 0)
    span = track.times[upper] - track.times[lower]
    weight = np.divide(moments - track.times[lower], span, out=np.ones_like(moments), where=span > 0)
    weight = np.clip(weight, 0.0, 1.0)
    joints = track.joints[lower] + (track.joints[upper] - track.joints[lower]) * weight[:, None, None]
    visibility = (
        track.visibility[lower] + (track.visibility[upper] - track.visibility[lower]) * weight[:, None]
    )
    return joints, visibility


def body_scale(joints: np.ndarray) -> np.ndarray:
    """Size of the person in each sample, usable from the front and from the side."""
    left, right = joints[..., Joint.LEFT_SHOULDER, :], joints[..., Joint.RIGHT_SHOULDER, :]
    nose = joints[..., Joint.NOSE, :]
    width = np.linalg.norm(left - right, axis=-1)
    height = np.linalg.norm(nose - (left + right) / 2, axis=-1)
    return np.maximum(width, NOSE_TO_SHOULDER_WIDTH * height)


def to_channels(joints: np.ndarray, visibility: np.ndarray) -> np.ndarray:
    """Turn ``(..., 40, 7, 2)`` joints into the ``(..., 21, 40)`` array a recogniser reads."""
    origin = (joints[..., Joint.LEFT_SHOULDER, :] + joints[..., Joint.RIGHT_SHOULDER, :]) / 2
    scale = np.maximum(np.median(body_scale(joints), axis=-1), SMALLEST_SCALE)
    relative = (joints - origin[..., None, :]) / scale[..., None, None, None]
    positions = relative.reshape(*relative.shape[:-2], 2 * JOINT_COUNT)
    return np.swapaxes(np.concatenate([positions, visibility], axis=-1), -1, -2).astype(np.float32)


def window_at(track: PoseTrack, newest: float) -> np.ndarray:
    """The window a recogniser sees at one moment."""
    return to_channels(*resample(track, sample_times(newest)))


def windows_over(
    track: PoseTrack, step: int = 1, minimum_history: float = 0.0
) -> tuple[np.ndarray, np.ndarray]:
    """Every window of a clip, as the game would see them one after another.

    Returns the end time of each window and an array of shape ``(windows, 21, 40)``.
    """
    first, last = track.times[0] + minimum_history, track.times[-1]
    count = max(1, int(np.floor((last - first) * RATE_HZ / step + 1e-6)) + 1)
    ends = first + np.arange(count) * step / RATE_HZ
    moments = ends[:, None] - np.arange(SAMPLES - 1, -1, -1) / RATE_HZ
    joints, visibility = resample(track, moments.reshape(-1))
    shape = (count, SAMPLES, JOINT_COUNT)
    return ends, to_channels(joints.reshape(*shape, 2), visibility.reshape(shape))
