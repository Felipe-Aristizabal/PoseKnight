"""What one decision costs: parameters, size on disk, and time on the graphics card and the processor."""

from __future__ import annotations

import time
from collections.abc import Callable
from pathlib import Path

import numpy as np
import onnx
import torch
from torch import nn

from poseknight_vision.data.download import load_sources
from poseknight_vision.motion.window import CHANNELS, SAMPLES
from poseknight_vision.paths import CONFIGS, DATA
from poseknight_vision.pose.catalogue import CATALOGUE, CHOSEN
from poseknight_vision.pose.rtmpose import unpacked
from poseknight_vision.recognition.network import MotionNetwork
from poseknight_vision.video.frames import CROP, FRAMES, prepare
from poseknight_vision.video.network import Head, normalise, split

WARM_UP, TIMED = 10, 50
THREADS = 4  # of the processor, the same for both, as a game would leave the rest for itself


def milliseconds(decide: Callable[[], object]) -> float:
    """The median time of one decision."""
    times = []
    for _ in range(WARM_UP + TIMED):
        start = time.perf_counter()
        decide()
        times.append(1000 * (time.perf_counter() - start))
    return float(np.median(times[WARM_UP:]))


def video_cost(network: nn.Module, picture: np.ndarray, scratch: Path, devices: list[str]) -> dict:
    """The whole video network: S3D up to its last block and the new linear layer.

    One decision prepares the newest picture and runs the network over 16 of them. ``scratch`` is a folder
    in which the weights are saved to see their size.
    """
    fixed, blocks = split(network)
    whole = nn.Sequential(fixed, Head(blocks)).eval()
    older = np.repeat(prepare(picture)[None, None], FRAMES - 1, axis=1)
    cost = {"parameters": sum(p.numel() for p in whole.parameters())}
    path = scratch / "size.pth"
    torch.save(whole.state_dict(), path)
    cost["megabytes"] = path.stat().st_size / 1e6
    path.unlink()
    for device in devices:
        whole.to(device)

        @torch.inference_mode()
        def decide(device: str = device) -> object:
            newest = prepare(picture)[None, None]
            pictures = torch.from_numpy(np.concatenate([older, newest], axis=1)).to(device)
            assert pictures.shape == (1, FRAMES, CROP, CROP, 3)
            return whole(normalise(pictures)).softmax(dim=1).cpu()

        cost[f"{device}_ms"] = milliseconds(decide)
    whole.to("cpu")
    return cost


def points_cost(picture: np.ndarray, scratch: Path, devices: list[str]) -> dict:
    """Pose network and motion network. Older pictures were already read, so only the newest one counts."""
    path = scratch / "size.pth"
    motion = MotionNetwork().eval()
    torch.save(motion.state_dict(), path)
    motion_bytes = path.stat().st_size
    path.unlink()
    source = load_sources(CONFIGS / "sources.toml")[CHOSEN.replace("-", "_")]
    pose_file = unpacked(DATA / source.file)
    pose_parameters = sum(int(np.prod(t.dims)) for t in onnx.load(pose_file).graph.initializer)
    cost = {
        "parameters": pose_parameters + motion.parameter_count,
        "megabytes": (pose_file.stat().st_size + motion_bytes) / 1e6,
        "pose_parameters": pose_parameters,
        "motion_parameters": motion.parameter_count,
    }
    window = np.zeros((1, CHANNELS, SAMPLES), dtype=np.float32)
    for device in devices:
        pose = CATALOGUE[CHOSEN](device=device)
        motion.to(device)

        @torch.inference_mode()
        def decide(device: str = device, pose=pose) -> object:
            pose.read(picture)
            return motion(torch.from_numpy(window).to(device)).softmax(dim=1).cpu()

        cost[f"{device}_ms"] = milliseconds(decide)
    motion.to("cpu")
    return cost
