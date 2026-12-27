"""Prepares the two ready-made networks for the game.

Their weights stay as the authors published them. What surrounds a network in the study, such as preparing
the picture and finding the peaks, moves into the file, so that the graphics card does all of it and the game
only hands in a picture and takes the answer.

Both networks are under the Apache License 2.0, which asks for a note in every changed file. The note is
stored in the properties of the ONNX file.
"""

from __future__ import annotations

from pathlib import Path
from typing import Any

import numpy as np
import onnx
from onnx import TensorProto, helper, numpy_helper

from poseknight_vision.pose.rtmpose import MEAN, SPREAD


def write_pose_network(source: Path, path: Path) -> None:
    """``picture`` in red, green and blue from 0 to 1 goes in. ``points`` comes out: for each of the 17 body
    points how far across and how far down it is, from 0 to 1, and how certain the network is."""
    model = onnx.load(source)
    graph = model.graph
    (picture,), (across, down) = graph.input, graph.output
    width, height = (output.type.tensor_type.shape.dim[2].dim_value for output in (across, down))
    before, after = _Workshop("prepared"), _Workshop("points")
    before.add("Sub", ["picture", before.constant("mean", (MEAN / 255).reshape(1, 3, 1, 1))], "centred")
    before.add("Mul", ["centred", before.constant("scale", (255 / SPREAD).reshape(1, 3, 1, 1))], picture.name)
    for name, output, steps in (("x", across.name, width), ("y", down.name, height)):
        after.add("ArgMax", [output], f"peak_{name}", axis=2, keepdims=1)
        after.add("Cast", [f"peak_{name}"], f"step_{name}", to=TensorProto.FLOAT)
        after.add("Div", [f"step_{name}", after.constant(f"steps_{name}", [steps])], f"place_{name}")
        after.add("ReduceMax", [output], f"height_{name}", axes=[2], keepdims=1)
    after.add("Min", ["height_x", "height_y"], "lower")
    after.add("Clip", ["lower", after.constant("zero", 0), after.constant("one", 1)], "certainty")
    after.add("Concat", ["place_x", "place_y", "certainty"], "points", axis=2)

    nodes = [*before.nodes, *graph.node, *after.nodes]
    del graph.node[:]
    graph.node.extend(nodes)
    graph.initializer.extend([*before.constants, *after.constants])
    _replace(graph.input, "picture", [1, 3, *(d.dim_value for d in picture.type.tensor_type.shape.dim[2:])])
    _replace(graph.output, "points", [1, 17, 3])
    _save(
        model,
        path,
        author="OpenMMLab, RTMPose-s (body7, 256x192)",
        home="https://github.com/open-mmlab/mmpose/tree/main/projects/rtmpose",
        changes="Fixed batch size of one, normalisation and search for the peaks added to the graph.",
    )


def write_silhouette_network(source: Path, path: Path) -> None:
    """``picture`` goes in as above, ``silhouette`` comes out: 1 where the person is and 0 elsewhere."""
    model = onnx.load(source)
    graph = model.graph
    (picture,), (silhouette,) = graph.input, graph.output
    for node in graph.node:
        node.input[:] = ["picture" if name == picture.name else name for name in node.input]
        node.output[:] = ["silhouette" if name == silhouette.name else name for name in node.output]
    sides = [dimension.dim_value for dimension in picture.type.tensor_type.shape.dim[2:]]
    _replace(graph.input, "picture", [1, 3, *sides])
    _replace(graph.output, "silhouette", [1, 1, *sides])
    _save(
        model,
        path,
        author="Google, MediaPipe Selfie Segmentation",
        home="https://huggingface.co/onnx-community/mediapipe_selfie_segmentation",
        changes="Fixed batch size of one, input and output renamed.",
    )


class _Workshop:
    """Collects new nodes and the numbers they need."""

    def __init__(self, prefix: str) -> None:
        self._prefix = prefix
        self.nodes: list[onnx.NodeProto] = []
        self.constants: list[onnx.TensorProto] = []

    def add(self, kind: str, inputs: list[str], output: str, **settings: Any) -> None:
        self.nodes.append(helper.make_node(kind, inputs, [output], f"{self._prefix}_{output}", **settings))

    def constant(self, name: str, value: Any) -> str:
        name = f"{self._prefix}_{name}"
        self.constants.append(numpy_helper.from_array(np.asarray(value, dtype=np.float32), name))
        return name


def _replace(values: Any, name: str, shape: list[int]) -> None:
    del values[:]
    values.append(helper.make_tensor_value_info(name, TensorProto.FLOAT, shape))


def _replace_one_sided_clips(graph: onnx.GraphProto) -> None:
    """A Clip without an upper limit is a Max. Unity 2.6 mixes them up if a network has both kinds of Clip:
    it chooses the kind at once, but calculates later on the graphics card."""
    for node in graph.node:
        if node.op_type == "Clip" and not any(node.input[2:]):
            node.op_type = "Max"
            del node.input[2:]


def _drop_defaults(model: onnx.ModelProto) -> None:
    """Unity warns about some settings even where they only repeat what the ONNX standard says anyway."""
    (opset,) = (entry.version for entry in model.opset_import if entry.domain == "")
    for node in model.graph.node:
        known = onnx.defs.get_schema(node.op_type, opset).attributes
        told = [setting for setting in node.attribute if not _repeats(setting, known[setting.name])]
        del node.attribute[:]
        node.attribute.extend(told)


def _repeats(setting: onnx.AttributeProto, standard: Any) -> bool:
    default = standard.default_value
    return default.type == setting.type and helper.get_attribute_value(default) == helper.get_attribute_value(
        setting
    )


def _save(model: onnx.ModelProto, path: Path, **notes: str) -> None:
    del model.graph.value_info[:]
    _replace_one_sided_clips(model.graph)
    _drop_defaults(model)
    helper.set_model_props(model, {**notes, "licence": "Apache-2.0"})
    onnx.checker.check_model(model, full_check=True)
    path.parent.mkdir(parents=True, exist_ok=True)
    onnx.save(model, path)
