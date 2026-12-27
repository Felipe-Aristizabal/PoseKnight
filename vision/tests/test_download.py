"""An interrupted download must continue where it stopped, and never lose what it already has."""

import http.server
import json
import threading
from dataclasses import replace
from functools import partial

import pytest

from poseknight_vision.data import download as subject
from poseknight_vision.data.download import Source, download, split_into_chunks

CONTENT = bytes(range(256)) * 12_000  # about 3 MB


class RangeServer(http.server.BaseHTTPRequestHandler):
    """Serves CONTENT in ranges and refuses the first ``failures`` requests."""

    def __init__(self, requested: list[int], failures: list[int], *arguments) -> None:
        self.requested, self.failures = requested, failures
        super().__init__(*arguments)

    def do_GET(self) -> None:
        start, end = (int(part) for part in self.headers["Range"].removeprefix("bytes=").split("-"))
        if self.failures and self.failures.pop():
            self.send_error(503)
            return
        self.requested.append(start)
        self.send_response(206)
        self.end_headers()
        self.wfile.write(CONTENT[start : end + 1])

    def log_message(self, format: str, *args: object) -> None:
        pass


@pytest.fixture
def server(monkeypatch):
    monkeypatch.setattr(subject.time, "sleep", lambda seconds: None)
    requested: list[int] = []
    failures: list[int] = []
    handler = partial(RangeServer, requested, failures)
    with http.server.ThreadingHTTPServer(("127.0.0.1", 0), handler) as running:
        threading.Thread(target=running.serve_forever, daemon=True).start()
        source = Source(
            "sample", f"http://127.0.0.1:{running.server_port}/", "a/sample.bin", len(CONTENT), chunk_mb=1
        )
        yield source, requested, failures
        running.shutdown()


def test_chunks_cover_the_file_exactly():
    chunks = split_into_chunks(10, 4)
    assert [(chunk.start, chunk.end) for chunk in chunks] == [(0, 3), (4, 7), (8, 9)]
    assert sum(chunk.length for chunk in chunks) == 10


def test_download_survives_a_failing_server(server, tmp_path):
    source, _, failures = server
    failures.extend([1, 1, 1])
    assert download(source, tmp_path).read_bytes() == CONTENT


def test_finished_parts_are_not_fetched_again(server, tmp_path):
    source, requested, _ = server
    megabyte = subject.MEGABYTE
    part = tmp_path / "a" / "sample.bin.part"
    part.parent.mkdir()
    part.write_bytes(CONTENT[:megabyte] + bytes(len(CONTENT) - megabyte))
    journal = {"layout": [len(CONTENT), megabyte], "done": [0]}
    part.with_name("sample.bin.part.json").write_text(json.dumps(journal))
    assert download(source, tmp_path).read_bytes() == CONTENT
    assert 0 not in requested


def test_wrong_content_is_reported(server, tmp_path):
    source, _, _ = server
    broken = replace(source, sha256="0" * 64)
    with pytest.raises(OSError, match="checksum"):
        download(broken, tmp_path)
