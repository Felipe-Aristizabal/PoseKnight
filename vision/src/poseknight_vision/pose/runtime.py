"""Running ONNX networks on the processor or the graphics card."""

from __future__ import annotations

from functools import cache
from pathlib import Path

import numpy as np
import onnxruntime as ort


@cache
def _load_cuda() -> None:
    """ONNX Runtime finds the CUDA libraries that were installed together with PyTorch."""
    import torch  # noqa: F401  (loading it first puts its CUDA libraries in reach)

    ort.preload_dlls(directory="")


_threads = 4


def limit_threads(threads: int) -> None:
    """For all networks loaded from now on. Many processes at once are faster if each uses few threads."""
    global _threads
    _threads = threads


class Network:
    """A network file with one input. ``device`` is ``cpu`` or ``cuda``."""

    def __init__(self, path: Path, device: str = "cpu") -> None:
        options = ort.SessionOptions()
        options.log_severity_level = 3
        options.intra_op_num_threads = _threads
        providers = ["CPUExecutionProvider"]
        if device == "cuda":
            _load_cuda()
            providers.insert(0, "CUDAExecutionProvider")
        self._session = ort.InferenceSession(str(path), options, providers=providers)
        if device == "cuda" and self._session.get_providers()[0] != "CUDAExecutionProvider":
            raise RuntimeError("ONNX Runtime fell back to the processor, so GPU timings would be wrong")
        self._input = self._session.get_inputs()[0]

    @property
    def input_shape(self) -> list:
        return self._input.shape

    @property
    def input_type(self) -> type[np.generic]:
        return {"tensor(float)": np.float32, "tensor(int32)": np.int32}[self._input.type]

    def run(self, tensor: np.ndarray) -> list[np.ndarray]:
        return [np.asarray(output) for output in self._session.run(None, {self._input.name: tensor})]
