"""From videos to movements, once per pose model, kept on disk for all later experiments."""

from __future__ import annotations

import json
from collections.abc import Callable, Iterable
from concurrent.futures import ProcessPoolExecutor
from dataclasses import asdict, dataclass
from pathlib import Path

import cv2
import numpy as np

from poseknight_vision.data.clips import ClipFile
from poseknight_vision.domain.actions import Action
from poseknight_vision.domain.track import PoseTrack
from poseknight_vision.paths import DATA
from poseknight_vision.pose.base import PoseModel
from poseknight_vision.pose.runtime import limit_threads

FEWEST_FRAMES = 8  # less than this is no movement


@dataclass(frozen=True)
class Clip:
    """A labelled movement. ``found`` is the share of the video's frames in which a person was found."""

    clip_id: str
    dataset: str
    group: str
    source_label: str
    action: Action
    lookalike: bool
    found: float
    track: PoseTrack


def read_track(video: Path, model: PoseModel) -> tuple[PoseTrack | None, float]:
    """Follow the person through a video. Frames without a person are left out, not guessed."""
    capture = cv2.VideoCapture(str(video))
    rate = capture.get(cv2.CAP_PROP_FPS) or 30.0
    model.reset()
    times, joints, confidence, frames = [], [], [], 0
    while True:
        there, frame = capture.read()
        if not there:
            break
        reading = model.read(cv2.cvtColor(frame, cv2.COLOR_BGR2RGB))
        if reading is not None:
            times.append(frames / rate)
            joints.append(reading.joints / frame.shape[0])
            confidence.append(reading.confidence)
        frames += 1
    capture.release()
    if len(times) < FEWEST_FRAMES:
        return None, len(times) / max(frames, 1)
    return PoseTrack(np.array(times), np.array(joints), np.array(confidence)), len(times) / frames


_model: PoseModel | None = None


def _prepare(make_model: Callable[[], PoseModel]) -> None:
    """Every worker process loads its own copy of the network once."""
    global _model
    cv2.setNumThreads(1)
    limit_threads(1)
    _model = make_model()


def _follow(file: ClipFile) -> Clip | None:
    assert _model is not None
    track, found = read_track(file.path, _model)
    if track is None:
        return None
    return Clip(
        file.clip_id, file.dataset, file.group, file.source_label, file.action, file.lookalike, found, track
    )


def follow_all(files: list[ClipFile], make_model: Callable[[], PoseModel], workers: int) -> list[Clip]:
    """Turn many videos into movements. Videos in which nobody was found are dropped."""
    with ProcessPoolExecutor(workers, initializer=_prepare, initargs=(make_model,)) as pool:
        return [clip for clip in pool.map(_follow, files, chunksize=8) if clip is not None]


def store(pose_model: str, dataset: str) -> Path:
    """Where the movements of a dataset are kept."""
    return DATA / "tracks" / pose_model / f"{dataset}.npz"


def save(clips: Iterable[Clip], path: Path) -> None:
    """All movements in one file: the numbers one after another, and a table that says which are whose."""
    clips = list(clips)
    table = [{**asdict(clip), "track": len(clip.track.times)} for clip in clips]
    path.parent.mkdir(parents=True, exist_ok=True)
    np.savez_compressed(
        path,
        table=json.dumps(table),
        times=np.concatenate([clip.track.times for clip in clips]),
        joints=np.concatenate([clip.track.joints for clip in clips]).astype(np.float32),
        visibility=np.concatenate([clip.track.visibility for clip in clips]).astype(np.float32),
    )


def load(path: Path) -> list[Clip]:
    with np.load(path) as stored:
        table = json.loads(str(stored["table"]))
        times, joints, visibility = stored["times"], stored["joints"], stored["visibility"]
    clips, start = [], 0
    for row in table:
        part = slice(start, start + row["track"])
        start = part.stop
        clips.append(
            Clip(
                clip_id=row["clip_id"],
                dataset=row["dataset"],
                group=row["group"],
                source_label=row["source_label"],
                action=Action(row["action"]),
                lookalike=row["lookalike"],
                found=row["found"],
                track=PoseTrack(times[part], joints[part], visibility[part]),
            )
        )
    return clips
