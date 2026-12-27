"""The picture tools of experiments 1 and 2."""

import json
import zipfile

import numpy as np
import pytest

from poseknight_vision.data.coco import find_portraits
from poseknight_vision.evaluation.damage import DAMAGES
from poseknight_vision.evaluation.joints import joint_similarity, mean_with_interval


def person(image: int, height: float, hidden: tuple[int, ...] = ()) -> dict:
    points = [[100 + k, 100 + 3 * k, 0 if k in hidden else 2] for k in range(17)]
    keypoints = [number for point in points for number in point]
    return {
        "image_id": image,
        "iscrowd": 0,
        "keypoints": keypoints,
        "bbox": [0, 0, 100, height],
        "area": 9000.0,
    }


def test_only_large_single_people_are_chosen(tmp_path):
    table = {
        "images": [{"id": n, "file_name": f"{n}.jpg", "height": 400, "width": 600} for n in range(1, 5)],
        "annotations": [
            person(1, 300),
            person(2, 100),  # too small
            person(3, 300),
            person(3, 300),  # two people
            person(4, 300, hidden=(5,)),  # no left shoulder
        ],
    }
    path = tmp_path / "annotations.zip"
    with zipfile.ZipFile(path, "w") as archive:
        archive.writestr("annotations/person_keypoints_val2017.json", json.dumps(table))
    portraits = find_portraits(path)
    assert [portrait.file for portrait in portraits] == ["1.jpg"]
    assert portraits[0].joints[1].tolist() == [105, 115]


def test_joint_similarity_is_one_for_a_hit_and_falls_with_distance():
    marked = np.random.default_rng(0).uniform(0, 300, (7, 2))
    assert joint_similarity(marked, marked, area=9000).min() == 1
    near = joint_similarity(marked + 3, marked, area=9000)
    far = joint_similarity(marked + 30, marked, area=9000)
    assert (near > far).all()
    assert joint_similarity(None, marked, area=9000).max() == 0


def test_interval_surrounds_the_mean():
    mean, low, high = mean_with_interval(np.random.default_rng(1).uniform(0, 1, 400))
    assert low < mean < high
    assert high - low < 0.1


@pytest.mark.parametrize("name", list(DAMAGES))
def test_damage_keeps_the_shape_and_grows_with_its_strength(name):
    rows, columns = np.mgrid[0:240, 0:320]
    picture = np.stack([rows, columns * 255 // 320, (rows // 8 + columns // 8) % 2 * 200], axis=2).astype(
        np.uint8
    )
    damage, levels = DAMAGES[name]
    errors = []
    for level in levels:
        spoiled = damage(picture, level, np.random.default_rng(0))
        assert spoiled.shape == picture.shape
        assert spoiled.dtype == np.uint8
        errors.append(np.abs(spoiled.astype(float) - picture).mean())
    assert errors == sorted(errors)
