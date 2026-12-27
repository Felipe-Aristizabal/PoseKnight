"""Which pictures of a video the network sees at each decision, and how they are prepared."""

from __future__ import annotations

from pathlib import Path

import cv2
import numpy as np

from poseknight_vision.data import clips
from poseknight_vision.data.clips import ClipFile, LabelTable
from poseknight_vision.motion.window import RATE_HZ, SAMPLES

FRAMES = 16
SHORT_SIDE = 256
CROP = 224
SPAN = (SAMPLES - 1) / RATE_HZ  # seconds, the same past that the motion network sees


def video_files(data: Path, labels: Path) -> dict[str, ClipFile]:
    """Every labelled video of the three datasets by ``clip_id``, as experiment 3 listed them."""
    folders = data / "datasets"
    listings = (
        clips.utd_mhad(folders / "utd_mhad" / "videos", LabelTable.read(labels, "utd_mhad")),
        clips.hmdb51(folders / "hmdb51" / "videos", LabelTable.read(labels, "hmdb51")),
        clips.ucf101(folders / "ucf101" / "videos", LabelTable.read(labels, "ucf101")),
    )
    return {file.clip_id: file for listing in listings for file in listing}


def frame_numbers(moments: np.ndarray, rate: float) -> np.ndarray:
    """``(moments, 16)`` frame numbers spread evenly over the time before each moment.

    Times before the start of the video give its first frame.
    """
    times = moments[:, None] - np.linspace(SPAN, 0.0, FRAMES)
    return np.maximum(np.rint(times * rate), 0).astype(np.int64)


def prepare(picture: np.ndarray) -> np.ndarray:
    """An RGB picture with its short side at 256 pixels, cut to the 224 pixels in the middle."""
    height, width = picture.shape[:2]
    scale = SHORT_SIDE / min(height, width)
    size = (max(CROP, round(width * scale)), max(CROP, round(height * scale)))
    resized = cv2.resize(picture, size, interpolation=cv2.INTER_AREA if scale < 1 else cv2.INTER_LINEAR)
    top, left = (size[1] - CROP) // 2, (size[0] - CROP) // 2
    return resized[top : top + CROP, left : left + CROP]


def read_clip(video: Path, moments: np.ndarray) -> tuple[np.ndarray, np.ndarray]:
    """The prepared pictures a clip needs, ``(pictures, 224, 224, 3)``, and which of them each moment sees."""
    capture = cv2.VideoCapture(str(video))
    numbers = frame_numbers(moments, capture.get(cv2.CAP_PROP_FPS) or 30.0)
    wanted = set(numbers.reshape(-1).tolist())
    pictures: dict[int, np.ndarray] = {}
    last = None
    for number in range(max(wanted) + 1):
        there, frame = capture.read()
        if not there:
            break
        last = frame
        if number in wanted:
            pictures[number] = prepare(cv2.cvtColor(frame, cv2.COLOR_BGR2RGB))
    capture.release()
    if last is None:
        raise OSError(f"cannot read {video}")
    # A video that ends before the last moment keeps showing its last picture.
    final = prepare(cv2.cvtColor(last, cv2.COLOR_BGR2RGB))
    for number in wanted - pictures.keys():
        pictures[number] = final
    order = np.array(sorted(pictures))
    return np.stack([pictures[number] for number in order]), np.searchsorted(order, numbers)
