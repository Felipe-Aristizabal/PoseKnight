"""A virtual webcam, and the mistakes a real pose model would make on its pictures."""

from __future__ import annotations

from dataclasses import dataclass

import numpy as np

from poseknight_vision.domain.skeleton import JOINT_COUNT, Joint
from poseknight_vision.domain.track import PoseTrack
from poseknight_vision.motion.synthetic.performance import RATE_HZ, Performance


@dataclass(frozen=True)
class Camera:
    """A webcam on a desk or a laptop. Pictures are measured in picture heights."""

    position: np.ndarray
    target: np.ndarray
    zoom: float
    aspect: float

    @staticmethod
    def random(rng: np.random.Generator) -> Camera:
        distance = rng.uniform(0.9, 2.6)
        return Camera(
            position=np.array([rng.normal(0, 0.25) * distance, rng.uniform(-0.35, 0.3), distance]),
            target=np.array([rng.normal(0, 0.12), rng.uniform(-0.25, 0.1), 0.0]),
            zoom=rng.uniform(0.9, 1.45),
            aspect=rng.choice([4 / 3, 16 / 9]),
        )

    def film(self, points: np.ndarray) -> np.ndarray:
        forward = self.target - self.position
        forward = forward / np.linalg.norm(forward)
        right = np.cross(forward, [0.0, 1.0, 0.0])
        right = right / np.linalg.norm(right)
        up = np.cross(right, forward)
        relative = points - self.position
        depth = np.maximum(relative @ forward, 0.15)
        across, down = relative @ right / depth, -(relative @ up) / depth
        return np.stack([self.aspect / 2 + self.zoom * across, 0.5 + self.zoom * down], axis=-1)


@dataclass(frozen=True)
class SyntheticMotion:
    """A made-up recording and what the person was doing at every 1/60 s."""

    track: PoseTrack
    labels: np.ndarray

    def label_at(self, moments: np.ndarray) -> np.ndarray:
        index = np.rint(np.asarray(moments) * RATE_HZ).astype(int)
        return self.labels[np.clip(index, 0, len(self.labels) - 1)]


def record(performance: Performance, camera: Camera, rng: np.random.Generator) -> SyntheticMotion:
    """Film a performance with the uneven frame rate of a real webcam."""
    duration = (len(performance.labels) - 1) / RATE_HZ
    pause = 1 / rng.uniform(12, 31)
    times = np.cumsum(np.maximum(pause * rng.normal(1, 0.08, int(duration / pause) + 2), pause / 3))
    times = times[(times < duration) & (rng.random(len(times)) > 0.03)]
    index = np.rint(times * RATE_HZ).astype(int)
    found, visibility = add_model_errors(camera.film(performance.joints[index]), times, camera.aspect, rng)
    return SyntheticMotion(PoseTrack(times, found, visibility), performance.labels)


def add_model_errors(
    seen: np.ndarray, times: np.ndarray, aspect: float, rng: np.random.Generator
) -> tuple[np.ndarray, np.ndarray]:
    """What a pose model makes of it: trembling points, blurred fast hands, guessed hidden ones."""
    frames = len(times)
    size = max(
        0.05,
        float(
            np.median(np.linalg.norm(seen[:, Joint.LEFT_SHOULDER] - seen[:, Joint.RIGHT_SHOULDER], axis=-1))
        ),
        1.4 * float(np.median(np.linalg.norm(seen[:, 0] - seen[:, 1:3].mean(1), axis=-1))),
    )
    speed = np.linalg.norm(np.gradient(seen, times, axis=0), axis=-1) / size
    outside = (seen[..., 0] < 0) | (seen[..., 0] > aspect) | (seen[..., 1] < 0) | (seen[..., 1] > 1)
    trembling = rng.uniform(0.004, 0.03) * np.array([0.6, 0.8, 0.8, 1.0, 1.0, 1.3, 1.3])
    spread = trembling + rng.uniform(0.0, 0.012) * np.minimum(speed, 12) + 0.10 * outside
    found = seen + rng.normal(0, 1, seen.shape) * (spread * size)[..., None]
    found += np.repeat(rng.normal(0, 0.02 * size, (1, JOINT_COUNT, 2)), frames, axis=0)

    visibility = np.where(outside, rng.uniform(0.0, 0.45), rng.uniform(0.85, 1.0))
    visibility = visibility - 0.04 * np.minimum(speed, 10) * rng.random()
    for joint in (Joint.LEFT_ELBOW, Joint.RIGHT_ELBOW, Joint.LEFT_WRIST, Joint.RIGHT_WRIST):
        if rng.random() < 0.25:  # lost for a moment
            first = rng.integers(frames)
            lost = slice(first, first + rng.integers(1, 6))
            found[lost, joint] += rng.normal(0, 0.35 * size, 2)
            visibility[lost, joint] *= rng.uniform(0.1, 0.8)
    return found, np.clip(visibility + rng.normal(0, 0.03, visibility.shape), 0.0, 1.0)
