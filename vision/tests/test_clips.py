"""File names must lead to the right action and the right group in every dataset."""

from pathlib import Path

import numpy as np
import pytest

from poseknight_vision.data import tracks
from poseknight_vision.data.clips import LabelTable, hmdb51, ucf101, utd_mhad
from poseknight_vision.domain.actions import Action
from poseknight_vision.domain.track import PoseTrack

LABELS = Path(__file__).parents[1] / "configs" / "labels.toml"


def files(folder: Path, *names: str) -> Path:
    for name in names:
        (folder / name).touch()
    return folder


def test_utd_mhad(tmp_path):
    files(tmp_path, "a1_s2_t3_color.avi", "a6_s8_t1_color.avi", "a5_s1_t1_color.avi", "a13_s1_t1_color.avi")
    clips = {clip.source_label: clip for clip in utd_mhad(tmp_path, LabelTable.read(LABELS, "utd_mhad"))}
    assert set(clips) == {"a1", "a6", "a13"}, "a throw (a5) is too close to a slash and must be left out"
    assert (clips["a1"].action, clips["a1"].group) == (Action.SLASH, "s2")
    assert clips["a6"].action is Action.BLOCK
    assert (clips["a13"].action, clips["a13"].lookalike) == (Action.IDLE, True)


def test_hmdb51_reads_labels_that_contain_other_labels(tmp_path):
    files(
        tmp_path,
        "My_film_sword_exercise_f_cm_np1_fr_med_0.avi",
        "My_film_sword_u_nm_np2_ri_goo_1.avi",
        "Archer_shoot_bow_h_nm_np1_ri_goo_1.avi",
        "Archer_shoot_bow_u_nm_np1_ri_goo_2.avi",
    )
    clips = hmdb51(tmp_path, LabelTable.read(LABELS, "hmdb51"))
    assert [(clip.source_label, clip.group) for clip in clips] == [
        ("shoot_bow", "Archer"),
        ("sword_exercise", "My_film"),
        ("sword", "My_film"),
    ], "clips that only show a head must be left out"


def test_ucf101(tmp_path):
    files(tmp_path, "v_Archery_g07_c02.avi", "v_Fencing_g01_c01.avi")
    (clip,) = ucf101(tmp_path, LabelTable.read(LABELS, "ucf101"))
    assert (clip.action, clip.group) == (Action.SHOOT, "g07")


def test_a_label_cannot_mean_two_things(tmp_path):
    table = tmp_path / "labels.toml"
    table.write_text(
        '[x]\nslash = ["a"]\nblock = ["a"]\nshoot = []\nidle = []\nlookalike = []\nignored = []\n'
    )
    with pytest.raises(ValueError, match="twice"):
        LabelTable.read(table, "x")


def test_saved_tracks_come_back_unchanged(tmp_path):
    rng = np.random.default_rng(0)
    clips = [
        tracks.Clip(
            f"x/{n}",
            "x",
            "g",
            "label",
            Action.SLASH,
            False,
            1.0,
            PoseTrack(np.arange(n) / 30, rng.random((n, 7, 2)), rng.random((n, 7))),
        )
        for n in (9, 12)
    ]
    tracks.save(clips, tmp_path / "tracks.npz")
    for before, after in zip(clips, tracks.load(tmp_path / "tracks.npz"), strict=True):
        assert (before.clip_id, before.action) == (after.clip_id, after.action)
        np.testing.assert_allclose(before.track.joints, after.track.joints, atol=1e-6)
