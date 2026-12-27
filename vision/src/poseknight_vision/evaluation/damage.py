"""What goes wrong with a webcam picture, in three strengths each."""

from __future__ import annotations

from collections.abc import Callable

import cv2
import numpy as np

from poseknight_vision.pictures import as_jpeg, decode

GAMMA = 2.2
PHOTONS = 1500.0  # that reach one pixel of a white wall in a bright room
READ_NOISE = 6.0  # that the sensor adds by itself, in photons


def dim_light(picture: np.ndarray, light: float, rng: np.random.Generator) -> np.ndarray:
    """A darker room. The camera turns up its sensitivity, which brings back the brightness and adds grain."""
    scene = (picture / 255.0) ** GAMMA * PHOTONS * light
    caught = rng.poisson(scene) + rng.normal(0, READ_NOISE, picture.shape)
    gain = min(1 / light, 12.0)
    return (255 * np.clip(caught / PHOTONS * gain, 0, 1) ** (1 / GAMMA)).astype(np.uint8)


def motion_blur(picture: np.ndarray, length: float, rng: np.random.Generator) -> np.ndarray:
    """Everything moved by ``length`` picture heights while the shutter was open."""
    size = max(3, round(length * picture.shape[0])) | 1
    kernel = np.zeros((size, size), dtype=np.float32)
    angle, half = rng.uniform(0, np.pi), size / 2
    reach = np.array([np.cos(angle), np.sin(angle)]) * half
    start, end = (np.rint(half + sign * reach).astype(int).tolist() for sign in (-1, 1))
    cv2.line(kernel, start, end, 1.0)
    return cv2.filter2D(picture, -1, kernel / kernel.sum())


def compression(picture: np.ndarray, quality: float, rng: np.random.Generator) -> np.ndarray:
    """JPEG, which is also what most webcams send over USB."""
    return decode(as_jpeg(picture, int(quality)))


def low_resolution(picture: np.ndarray, lines: float, rng: np.random.Generator) -> np.ndarray:
    """Only ``lines`` rows of pixels, enlarged again."""
    height, width = picture.shape[:2]
    small = cv2.resize(picture, (round(width * lines / height), int(lines)), interpolation=cv2.INTER_AREA)
    return cv2.resize(small, (width, height), interpolation=cv2.INTER_LINEAR)


Damage = Callable[[np.ndarray, float, np.random.Generator], np.ndarray]

# From annoying to awful.
DAMAGES: dict[str, tuple[Damage, tuple[float, float, float]]] = {
    "dim light": (dim_light, (0.15, 0.05, 0.015)),
    "motion blur": (motion_blur, (0.02, 0.05, 0.10)),
    "compression": (compression, (25, 10, 4)),
    "low resolution": (low_resolution, (160, 96, 56)),
}
