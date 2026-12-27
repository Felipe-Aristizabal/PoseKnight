"""Get the videos out of the downloaded archives."""

from __future__ import annotations

import shutil
import subprocess
import zipfile
from pathlib import Path

_SEVEN_ZIP = Path("C:/Program Files/7-Zip/7z.exe")


def unzip(archive: Path, target: Path) -> Path:
    """Unpack once. A half-finished folder from an interrupted run is started again."""
    done = target / ".complete"
    if not done.exists():
        with zipfile.ZipFile(archive) as files:
            files.extractall(target)
        done.touch()
    return target


def unpack_hmdb51(archive: Path, target: Path) -> Path:
    """HMDB51 is one RAR file that holds one RAR file for each of its 51 classes."""
    done = target / ".complete"
    if not done.exists():
        inner = target / "classes"
        _unrar(archive, inner)
        for part in sorted(inner.rglob("*.rar")):
            _unrar(part, target)
        shutil.rmtree(inner)
        done.touch()
    return target


def _unrar(archive: Path, target: Path) -> None:
    target.mkdir(parents=True, exist_ok=True)
    seven_zip = shutil.which("7z") or (str(_SEVEN_ZIP) if _SEVEN_ZIP.exists() else None)
    if seven_zip:
        command = [seven_zip, "x", "-y", "-bso0", "-bsp0", f"-o{target}", str(archive)]
    elif unrar := shutil.which("unrar"):
        command = [unrar, "x", "-idq", "-o+", str(archive), f"{target}/"]
    else:
        raise RuntimeError("7-Zip or unrar is needed to open the HMDB51 archive")
    subprocess.run(command, check=True)
