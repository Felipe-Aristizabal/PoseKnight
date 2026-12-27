"""The motion window must not change when the camera, the distance or the frame rate changes."""

import numpy as np
import pytest

from poseknight_vision.domain.skeleton import JOINT_COUNT, MIRROR, Joint
from poseknight_vision.domain.track import PoseTrack
from poseknight_vision.motion.window import CHANNELS, SAMPLES, body_scale, window_at, windows_over


def moving_track(rate: float = 30.0, seconds: float = 2.0) -> PoseTrack:
    """A person whose right hand draws a slow circle."""
    times = np.arange(0, seconds, 1 / rate)
    rest = np.array([[0.7, 0.3], [0.8, 0.5], [0.6, 0.5], [0.85, 0.7], [0.55, 0.7], [0.85, 0.9], [0.5, 0.9]])
    joints = np.repeat(rest[None], len(times), axis=0)
    joints[:, Joint.RIGHT_WRIST, 0] += 0.1 * np.sin(2 * times)
    joints[:, Joint.RIGHT_WRIST, 1] += 0.1 * np.cos(2 * times)
    return PoseTrack(times, joints, np.ones((len(times), JOINT_COUNT)))


def test_shape_and_type():
    window = window_at(moving_track(), newest=1.5)
    assert window.shape == (CHANNELS, SAMPLES)
    assert window.dtype == np.float32


def test_moving_and_zooming_the_camera_changes_nothing():
    track = moving_track()
    seen_differently = PoseTrack(track.times, track.joints * 1.7 + np.array([0.4, -0.2]), track.visibility)
    np.testing.assert_allclose(window_at(track, 1.5), window_at(seen_differently, 1.5), atol=1e-5)


def test_slow_camera_gives_almost_the_same_window():
    fast, slow = window_at(moving_track(rate=60), 1.5), window_at(moving_track(rate=15), 1.5)
    np.testing.assert_allclose(fast, slow, atol=0.02)


def test_history_before_the_first_frame_repeats_the_first_frame():
    window = window_at(moving_track(), newest=0.0)
    np.testing.assert_allclose(window, np.repeat(window[:, :1], SAMPLES, axis=1), atol=1e-6)


def test_side_view_keeps_a_useful_scale():
    front = moving_track().joints
    side = front.copy()
    middle = (front[:, Joint.LEFT_SHOULDER] + front[:, Joint.RIGHT_SHOULDER]) / 2
    side[:, Joint.LEFT_SHOULDER] = side[:, Joint.RIGHT_SHOULDER] = middle
    assert body_scale(side).min() > 0.5 * body_scale(front).max()


def test_windows_over_agrees_with_single_windows():
    track = moving_track()
    ends, windows = windows_over(track, step=5)
    assert ends[-1] <= track.times[-1] + 1e-9
    for end, window in zip(ends, windows, strict=True):
        np.testing.assert_allclose(window, window_at(track, end), atol=1e-6)


def test_mirror_twice_is_the_original():
    track = moving_track()
    twice = track.mirrored().mirrored()
    np.testing.assert_allclose(twice.joints, track.joints)
    assert sorted(MIRROR) == list(range(JOINT_COUNT))


def test_track_rejects_time_running_backwards():
    track = moving_track()
    with pytest.raises(ValueError, match="increasing"):
        PoseTrack(track.times[::-1], track.joints, track.visibility)
