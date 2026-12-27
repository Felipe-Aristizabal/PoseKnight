"""Download public datasets and models in parallel parts, and resume after an interruption.

Only the standard library is used, so this file also runs before the environment exists:

    python download.py --sources ../../../configs/sources.toml --root D:/PoseKnightData coco_images

Every source is described in ``configs/sources.toml`` with its home page and licence. Nothing that is
downloaded here is stored in the repository.
"""

from __future__ import annotations

import argparse
import hashlib
import http.client
import json
import sys
import threading
import time
import tomllib
import urllib.error
import urllib.request
from concurrent.futures import ThreadPoolExecutor, as_completed
from dataclasses import dataclass
from pathlib import Path

MEGABYTE = 1024 * 1024
HEADERS = {"User-Agent": "dataset-downloader/1.0"}


@dataclass(frozen=True)
class Source:
    """One remote file, and how it may be fetched without straining its server."""

    name: str
    url: str
    file: str
    size: int
    connections: int = 4
    chunk_mb: int = 8
    sha256: str | None = None


@dataclass(frozen=True)
class Chunk:
    index: int
    start: int
    end: int  # inclusive, as in an HTTP Range header

    @property
    def length(self) -> int:
        return self.end - self.start + 1


def load_sources(path: Path) -> dict[str, Source]:
    """Read the source list. Keys that only document a source (licence, home page) are ignored here."""
    fields = Source.__dataclass_fields__.keys()
    table = tomllib.loads(path.read_text(encoding="utf-8"))
    return {
        name: Source(name=name, **{key: value for key, value in entry.items() if key in fields})
        for name, entry in table.items()
    }


def split_into_chunks(size: int, chunk_bytes: int) -> list[Chunk]:
    return [
        Chunk(index, start, min(start + chunk_bytes, size) - 1)
        for index, start in enumerate(range(0, size, chunk_bytes))
    ]


class PartialFile:
    """A pre-sized file on disk plus a small journal of the chunks that are already complete."""

    def __init__(self, target: Path, size: int, chunks: list[Chunk]) -> None:
        self._target = target
        self._data = target.with_name(target.name + ".part")
        self._journal = target.with_name(target.name + ".part.json")
        self._layout = [size, chunks[0].length]
        self._lock = threading.Lock()
        target.parent.mkdir(parents=True, exist_ok=True)
        saved = self._read_journal()
        self._done: set[int] = self._adopt_sequential_download(chunks) if saved is None else saved
        if saved is None:
            with open(self._data, "ab") as handle:
                handle.truncate(size)
            self._save_journal()

    def _read_journal(self) -> set[int] | None:
        """Chunks finished by an earlier run, or None when there is nothing usable to continue."""
        if not (self._data.exists() and self._journal.exists()):
            return None
        saved = json.loads(self._journal.read_text(encoding="utf-8"))
        return set(saved["done"]) if saved["layout"] == self._layout else None

    def _adopt_sequential_download(self, chunks: list[Chunk]) -> set[int]:
        """Keep the finished start of a file that another tool was downloading in one piece."""
        if not self._target.exists():
            return set()
        received = self._target.stat().st_size
        self._target.replace(self._data)
        return {chunk.index for chunk in chunks if chunk.end < received}

    def _save_journal(self) -> None:
        content = json.dumps({"layout": self._layout, "done": sorted(self._done)})
        self._journal.write_text(content, encoding="utf-8")

    def missing(self, chunks: list[Chunk]) -> list[Chunk]:
        return [chunk for chunk in chunks if chunk.index not in self._done]

    def write(self, chunk: Chunk, payload: bytes) -> None:
        with open(self._data, "r+b") as handle:
            handle.seek(chunk.start)
            handle.write(payload)
        with self._lock:
            self._done.add(chunk.index)
            self._save_journal()

    def finish(self) -> None:
        self._data.replace(self._target)
        self._journal.unlink(missing_ok=True)


def fetch_chunk(url: str, chunk: Chunk, attempts: int = 12) -> bytes:
    """Fetch one byte range, waiting a little longer after each failure."""
    request = urllib.request.Request(url, headers={**HEADERS, "Range": f"bytes={chunk.start}-{chunk.end}"})
    for attempt in range(1, attempts + 1):
        try:
            with urllib.request.urlopen(request, timeout=60) as response:
                if response.status != 206:
                    raise OSError(f"server ignored the range request (status {response.status})")
                payload = response.read()
            if len(payload) == chunk.length:
                return payload
            problem: Exception = OSError(f"got {len(payload)} of {chunk.length} bytes")
        except urllib.error.HTTPError as error:
            if error.code in (401, 403, 404, 410):
                raise
            problem = error
        except (OSError, http.client.HTTPException) as error:
            problem = error  # a dropped connection or a cut-off answer: worth another try
        if attempt == attempts:
            raise problem
        time.sleep(min(2**attempt, 60))
    raise AssertionError("unreachable")


def sha256_of(path: Path) -> str:
    with open(path, "rb") as handle:
        return hashlib.file_digest(handle, "sha256").hexdigest()


def download(source: Source, root: Path) -> Path:
    """Bring one source to ``root``. Returns at once when the finished file is already there."""
    target = root / source.file
    if target.exists() and target.stat().st_size == source.size:
        print(f"[{source.name}] already complete", flush=True)
        return target

    chunks = split_into_chunks(source.size, source.chunk_mb * MEGABYTE)
    partial = PartialFile(target, source.size, chunks)
    missing = partial.missing(chunks)
    started, received, reported = time.monotonic(), 0, 0.0
    print(f"[{source.name}] {len(missing)} of {len(chunks)} parts to fetch", flush=True)

    with ThreadPoolExecutor(max_workers=source.connections) as pool:
        waiting = {pool.submit(fetch_chunk, source.url, chunk): chunk for chunk in missing}
        for finished, future in enumerate(as_completed(waiting), start=1):
            chunk = waiting[future]
            partial.write(chunk, future.result())
            received += chunk.length
            elapsed = time.monotonic() - started
            if elapsed - reported > 30 or finished == len(missing):
                reported = elapsed
                left = sum(c.length for c in missing) - received
                speed = received / elapsed
                print(
                    f"[{source.name}] {finished}/{len(missing)} parts, {speed / MEGABYTE:.2f} MB/s, "
                    f"about {left / speed / 60:.0f} min left",
                    flush=True,
                )

    partial.finish()
    if source.sha256 and sha256_of(target) != source.sha256:
        raise OSError(f"{source.name}: checksum does not match, delete {target} and try again")
    print(f"[{source.name}] complete: {target}", flush=True)
    return target


def main() -> int:
    parser = argparse.ArgumentParser(
        description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter
    )
    parser.add_argument("names", nargs="*", help="sources to fetch (default: all)")
    parser.add_argument("--sources", type=Path, required=True)
    parser.add_argument("--root", type=Path, required=True, help="folder outside the repository")
    options = parser.parse_args()

    sources = load_sources(options.sources)
    unknown = set(options.names) - sources.keys()
    if unknown:
        parser.error(f"unknown sources: {', '.join(sorted(unknown))}")

    failures = 0
    for name in options.names or sources:
        try:
            download(sources[name], options.root)
        except (OSError, http.client.HTTPException) as error:
            failures += 1
            print(f"[{name}] failed: {error}", file=sys.stderr, flush=True)
    return 1 if failures else 0


if __name__ == "__main__":
    raise SystemExit(main())
