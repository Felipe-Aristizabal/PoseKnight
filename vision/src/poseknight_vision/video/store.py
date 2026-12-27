"""The output of the fixed part of S3D for every decision, computed once and kept on disk.

One file per dataset, read through a memory map, so the gigabytes never have to fit into memory. Because the
output is stored, training cannot vary the pictures (shift, colour, speed). That is a limit of the comparison:
the motion network learns from varied movements, the video network does not.
"""

from __future__ import annotations

import json
import shutil
import time
from collections.abc import Sequence
from pathlib import Path
from typing import Any

import cv2
import numpy as np
import torch
from torch import nn
from torch.utils.data import DataLoader, Dataset

from poseknight_vision.data.clips import ClipFile
from poseknight_vision.data.tracks import Clip
from poseknight_vision.paths import DATA
from poseknight_vision.video.frames import read_clip
from poseknight_vision.video.moments import Decisions
from poseknight_vision.video.network import STORED, normalise

SEEN = DATA / "video" / "s3d"
KEEP_FREE = 20 * 1024**3  # bytes that must remain on the disk


def bytes_needed(decisions: int) -> int:
    return decisions * int(np.prod(STORED)) * 2


def check_space(folder: Path, decisions: int) -> None:
    """Better to stop before the first video than when the disk is full."""
    folder.mkdir(parents=True, exist_ok=True)
    left = shutil.disk_usage(folder).free - bytes_needed(decisions)
    if left < KEEP_FREE:
        raise RuntimeError(
            f"storing {bytes_needed(decisions) / 1024**3:.1f} GB would leave only {left / 1024**3:.1f} GB "
            f"free on the disk of {folder}. At least {KEEP_FREE / 1024**3:.0f} GB must remain."
        )


class _Videos(Dataset):
    def __init__(self, files: Sequence[ClipFile], moments: Sequence[np.ndarray]) -> None:
        self._files, self._moments = list(files), list(moments)

    def __len__(self) -> int:
        return len(self._files)

    def __getitem__(self, index: int) -> tuple[np.ndarray, np.ndarray]:
        cv2.setNumThreads(1)
        return read_clip(self._files[index].path, self._moments[index])


@torch.inference_mode()
def _see(fixed: nn.Module, pictures: torch.Tensor, seen: np.ndarray, batch: list[int]) -> np.ndarray:
    """Run the fixed part over one clip. A full graphics card halves ``batch`` for good."""
    parts, start = [], 0
    while start < len(seen):
        try:
            chosen = torch.from_numpy(seen[start : start + batch[0]]).to(pictures.device)
            with torch.autocast(pictures.device.type, torch.float16):
                out = fixed(normalise(pictures[chosen]))
            parts.append(out.half().cpu().numpy())
            start += len(chosen)
        except torch.cuda.OutOfMemoryError:
            if batch[0] == 1:
                raise
            batch[0] //= 2
            torch.cuda.empty_cache()
            print(f"graphics memory is full, batch size is now {batch[0]}", flush=True)
    return np.concatenate(parts)


def extract(
    folder: Path,
    name: str,
    clips: Sequence[Clip],
    files: dict[str, ClipFile],
    fixed: nn.Module,
    device: str,
    batch: int = 32,
    workers: int = 6,
) -> None:
    """Store what ``fixed`` sees in all decisions of one dataset. A finished dataset is not repeated."""
    moments = Decisions(clips).ends
    index = {clip.clip_id: ends.tolist() for clip, ends in zip(clips, moments, strict=True)}
    data, table = folder / f"{name}.npy", folder / f"{name}.json"
    if table.exists() and data.exists() and json.loads(table.read_text(encoding="utf-8")) == index:
        print(f"{name}: already stored", flush=True)
        return
    total = sum(len(ends) for ends in moments)
    check_space(folder, total)
    table.unlink(missing_ok=True)
    part = folder / f"{name}.part.npy"
    stored = np.lib.format.open_memmap(part, mode="w+", dtype=np.float16, shape=(total, *STORED))
    videos = _Videos([files[clip.clip_id] for clip in clips], moments)
    loader = DataLoader(videos, batch_size=None, num_workers=workers, collate_fn=_unchanged)
    fixed = fixed.to(device).eval()
    size, row, start = [batch], 0, time.perf_counter()
    for number, (pictures, seen) in enumerate(loader, start=1):
        out = _see(fixed, torch.from_numpy(pictures).to(device), seen, size)
        stored[row : row + len(out)] = out
        row += len(out)
        if number % 250 == 0 or number == len(clips):
            print(
                f"{name}: {number}/{len(clips)} clips, {row} decisions, {time.perf_counter() - start:.0f} s",
                flush=True,
            )
    stored.flush()
    del stored
    part.replace(data)
    table.write_text(json.dumps(index), encoding="utf-8")


def _unchanged(item: Any) -> Any:
    """Keeps one clip as it is, without stacking."""
    return item


class Stored:
    """The stored outputs of some clips, numbered like the decisions of ``Decisions(clips)``."""

    def __init__(self, folder: Path, names: Sequence[str], clips: Sequence[Clip]) -> None:
        places: dict[str, tuple[int, int, int]] = {}
        self._maps = []
        for number, name in enumerate(names):
            index = json.loads((folder / f"{name}.json").read_text(encoding="utf-8"))
            row = 0
            for clip_id, ends in index.items():
                places[clip_id] = (number, row, len(ends))
                row += len(ends)
            self._maps.append(np.load(folder / f"{name}.npy", mmap_mode="r"))
        found = [places[clip.clip_id] for clip in clips]
        self._file = np.concatenate([np.full(count, number) for number, _, count in found])
        self._row = np.concatenate([np.arange(first, first + count) for _, first, count in found])

    def __len__(self) -> int:
        return len(self._row)

    def read(self, rows: np.ndarray) -> np.ndarray:
        """A copy of some decisions, ``(n, 832, 2, 7, 7)`` in half precision."""
        out = np.empty((len(rows), *STORED), dtype=np.float16)
        for number, stored in enumerate(self._maps):
            mine = self._file[rows] == number
            out[mine] = stored[self._row[rows[mine]]]
        return out
