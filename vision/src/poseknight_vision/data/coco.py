"""Pictures of COCO that look like a webcam: one person, large enough, with visible shoulders."""

from __future__ import annotations

import json
import zipfile
from dataclasses import dataclass
from pathlib import Path

import numpy as np

from poseknight_vision.domain.skeleton import COCO_INDICES, Joint
from poseknight_vision.pictures import decode

SMALLEST_SHARE = 0.4  # of the picture's height that the person must fill
FEWEST_JOINTS = 5  # of the seven upper-body joints that must be labelled


@dataclass(frozen=True)
class Portrait:
    """A picture of one person, with the joints that people marked by hand."""

    file: str
    joints: np.ndarray  # (7, 2) pixels
    labelled: np.ndarray  # (7,) true where a person marked the joint
    area: float  # of the person in pixels, COCO's measure for how far off a joint may be


def find_portraits(annotations: Path) -> list[Portrait]:
    """Choose the pictures by their annotations alone, before any model has seen them."""
    with zipfile.ZipFile(annotations) as archive:
        table = json.loads(archive.read("annotations/person_keypoints_val2017.json"))
    pictures = {picture["id"]: picture for picture in table["images"]}
    people: dict[int, list[dict]] = {}
    for person in table["annotations"]:
        people.setdefault(person["image_id"], []).append(person)

    portraits = []
    for number, group in sorted(people.items()):
        if len(group) != 1 or group[0]["iscrowd"]:
            continue
        person, picture = group[0], pictures[number]
        points = np.array(person["keypoints"], dtype=float).reshape(17, 3)[list(COCO_INDICES)]
        labelled = points[:, 2] > 0
        shoulders = labelled[[Joint.LEFT_SHOULDER, Joint.RIGHT_SHOULDER]].all()
        if (
            shoulders
            and labelled.sum() >= FEWEST_JOINTS
            and person["bbox"][3] >= SMALLEST_SHARE * picture["height"]
        ):
            portraits.append(Portrait(picture["file_name"], points[:, :2], labelled, person["area"]))
    return portraits


class PictureArchive:
    """Reads pictures straight out of the downloaded zip file."""

    def __init__(self, archive: Path) -> None:
        self._archive = zipfile.ZipFile(archive)

    def read(self, file: str) -> np.ndarray:
        """The picture in RGB."""
        data = np.frombuffer(self._archive.read(f"val2017/{file}"), dtype=np.uint8)
        return decode(data)
