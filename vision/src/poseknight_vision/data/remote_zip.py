"""Read single files out of a zip archive on a web server, without downloading the whole archive.

UCF101 is a 7 GB archive and this study needs about a sixth of it. A zip file lists its contents at the
end, and web servers can send any part of a file, so only the wanted clips have to travel.
"""

from __future__ import annotations

import io
import urllib.request
import zipfile
from collections.abc import Callable
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

from poseknight_vision.data.download import HEADERS, Chunk, fetch_chunk


class RemoteFile(io.RawIOBase):
    """A web file that can be read from any position. Reads go through one block kept in memory."""

    def __init__(self, url: str, size: int, block_bytes: int = 1024 * 1024) -> None:
        super().__init__()
        self._url = url
        self._size = size
        self._block_bytes = block_bytes
        self._position = 0
        self._block_start = 0
        self._block = b""

    def readable(self) -> bool:
        return True

    def seekable(self) -> bool:
        return True

    def tell(self) -> int:
        return self._position

    def seek(self, offset: int, whence: int = io.SEEK_SET) -> int:
        origin = {io.SEEK_SET: 0, io.SEEK_CUR: self._position, io.SEEK_END: self._size}[whence]
        self._position = max(0, min(self._size, origin + offset))
        return self._position

    def readinto(self, buffer) -> int:
        wanted = min(len(buffer), self._size - self._position)
        if wanted <= 0:
            return 0
        if not self._holds(self._position):
            self._load(self._position, max(wanted, self._block_bytes))
        offset = self._position - self._block_start
        piece = self._block[offset : offset + wanted]
        buffer[: len(piece)] = piece
        self._position += len(piece)
        return len(piece)

    def _holds(self, position: int) -> bool:
        return self._block_start <= position < self._block_start + len(self._block)

    def _load(self, start: int, length: int) -> None:
        end = min(start + length, self._size) - 1
        self._block = fetch_chunk(self._url, Chunk(0, start, end))
        self._block_start = start


def final_url(url: str) -> str:
    """Follow redirects once, so that every later range request goes straight to the storage server."""
    request = urllib.request.Request(url, headers=HEADERS, method="HEAD")
    with urllib.request.urlopen(request, timeout=60) as response:
        return response.url


def extract_members(
    url: str, size: int, wanted: Callable[[str], bool], target: Path, connections: int = 4
) -> list[Path]:
    """Copy every archive member whose name is ``wanted`` into ``target``, skipping finished ones."""
    direct = final_url(url)
    with zipfile.ZipFile(io.BufferedReader(RemoteFile(direct, size))) as archive:
        members = [info for info in archive.infolist() if not info.is_dir() and wanted(info.filename)]

    target.mkdir(parents=True, exist_ok=True)
    paths = [target / Path(info.filename).name for info in members]
    open_jobs = [
        (info, path)
        for info, path in zip(members, paths, strict=True)
        if not path.exists() or path.stat().st_size != info.file_size
    ]
    print(f"{len(members)} files wanted, {len(open_jobs)} to fetch", flush=True)

    def copy_share(jobs: list[tuple[zipfile.ZipInfo, Path]]) -> None:
        # Each worker has its own view of the archive: a zip reader is not safe to share between threads.
        with zipfile.ZipFile(io.BufferedReader(RemoteFile(direct, size))) as archive:
            for info, path in jobs:
                path.write_bytes(archive.read(info))

    shares = [open_jobs[worker::connections] for worker in range(connections)]
    with ThreadPoolExecutor(max_workers=connections) as pool:
        list(pool.map(copy_share, [share for share in shares if share]))
    return paths
