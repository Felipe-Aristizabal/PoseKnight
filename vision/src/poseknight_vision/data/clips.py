"""Which video shows which action, and who is in it.

Every dataset hides this in its file names in a different way. Nothing after this module knows the difference.
"""

from __future__ import annotations

import re
import tomllib
from collections.abc import Callable, Iterable
from dataclasses import dataclass
from pathlib import Path

from poseknight_vision.domain.actions import Action


@dataclass(frozen=True)
class ClipFile:
    """A labelled video.

    ``group`` names the person or the film a clip was cut from. All clips of one group stay on the same side
    of every split. Otherwise a test would reward recognising the person or the place.
    """

    path: Path
    dataset: str
    group: str
    source_label: str
    action: Action
    lookalike: bool  # not an action, but easily mistaken for one

    @property
    def clip_id(self) -> str:
        return f"{self.dataset}/{self.path.stem}"


@dataclass(frozen=True)
class LabelTable:
    """The part of ``configs/labels.toml`` that belongs to one dataset."""

    actions: dict[str, Action]
    lookalikes: frozenset[str]

    @staticmethod
    def without_meaning(labels: Iterable[str]) -> LabelTable:
        """For clips that only serve as examples of moving people. Their action must not be used."""
        return LabelTable(dict.fromkeys(labels, Action.IDLE), frozenset())

    @staticmethod
    def read(path: Path, dataset: str) -> LabelTable:
        table = tomllib.loads(path.read_text(encoding="utf-8"))[dataset]
        named = [label for labels in table.values() for label in labels]
        if len(named) != len(set(named)):
            raise ValueError(f"{dataset}: a label appears twice in {path}")
        actions = {label: Action.IDLE for label in (*table["idle"], *table["lookalike"])}
        for action in (Action.SLASH, Action.BLOCK, Action.SHOOT):
            actions.update({label: action for label in table[action.name.lower()]})
        return LabelTable(actions, frozenset(table["lookalike"]))


# UTD-MHAD only numbers its actions.
UTD_MHAD_TITLES = {
    "a1": "swipe to the left",
    "a2": "swipe to the right",
    "a3": "wave",
    "a4": "clap",
    "a5": "throw",
    "a6": "cross the arms",
    "a7": "basketball throw",
    "a8": "cross in the air",
    "a9": "circle in the air",
    "a10": "circle, other way round",
    "a11": "triangle in the air",
    "a12": "bowling",
    "a13": "boxing",
    "a14": "baseball swing",
    "a15": "tennis forehand",
    "a16": "arm curl",
    "a17": "tennis serve",
    "a18": "push with both hands",
    "a19": "knock on a door",
    "a20": "catch",
    "a21": "pick up and throw",
    "a22": "jog on the spot",
    "a23": "walk on the spot",
    "a24": "stand up",
    "a25": "sit down",
    "a26": "lunge",
    "a27": "squat",
}


def in_plain_words(label: str) -> str:
    """The name of a class for readers: ``a14``, ``swing_baseball`` and ``TennisSwing`` become words."""
    spaced = re.sub(r"(?<=[a-z])(?=[A-Z])", " ", label).replace("_", " ").lower()
    return UTD_MHAD_TITLES.get(label, spaced)


# How each dataset names its files: what was filmed, and who or what the clip belongs to.
UTD_MHAD = re.compile(r"(?P<label>a\d+)_(?P<group>s\d+)_t\d+_color")
HMDB51 = re.compile(
    r"(?P<group>.+)_(?P<label>LABELS)_(?P<body>[hufl])_(?P<camera>cm|nm)_np(?P<people>\d)_(?P<view>\w\w)_(?P<quality>\w+)_\d+"
)
UCF101 = re.compile(r"v_(?P<label>\w+?)_(?P<group>g\d+)_c(?P<clip>\d+)")


def _list(
    dataset: str,
    videos: Iterable[Path],
    pattern: re.Pattern[str],
    labels: LabelTable,
    wanted: Callable[[re.Match[str]], bool] = lambda match: True,
) -> list[ClipFile]:
    clips = []
    for path in sorted(videos):
        match = pattern.fullmatch(path.stem)
        if match and match["label"] in labels.actions and wanted(match):
            label = match["label"]
            clips.append(
                ClipFile(
                    path, dataset, match["group"], label, labels.actions[label], label in labels.lookalikes
                )
            )
    return clips


def utd_mhad(folder: Path, labels: LabelTable) -> list[ClipFile]:
    return _list("utd_mhad", folder.rglob("*.avi"), UTD_MHAD, labels)


def hmdb51(folder: Path, labels: LabelTable) -> list[ClipFile]:
    """Only clips that show the whole upper body: a game cannot react to arms it does not see."""
    names = "|".join(sorted(labels.actions, key=len, reverse=True))
    pattern = re.compile(HMDB51.pattern.replace("LABELS", names))
    return _list("hmdb51", folder.rglob("*.avi"), pattern, labels, lambda match: match["body"] in "uf")


def ucf101(folder: Path, labels: LabelTable) -> list[ClipFile]:
    return _list("ucf101", folder.rglob("*.avi"), UCF101, labels)
