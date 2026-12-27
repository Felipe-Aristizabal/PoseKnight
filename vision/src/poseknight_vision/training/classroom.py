"""Runs any kind of training on any split, with everything shared between runs prepared only once."""

from __future__ import annotations

import copy
from collections.abc import Sequence
from dataclasses import dataclass
from functools import cached_property

import numpy as np
import torch

from poseknight_vision.data.splits import Split, keep_share
from poseknight_vision.data.tracks import Clip
from poseknight_vision.evaluation.reactions import ClipWindows, Reactions, react
from poseknight_vision.evaluation.scoreboard import gather
from poseknight_vision.recognition.network import MotionNetwork, NetworkRecogniser
from poseknight_vision.recognition.trigger import TriggerSettings
from poseknight_vision.training.lessons import learn_clips, learn_moments, learn_to_fill_gaps
from poseknight_vision.training.material import RealClips, SyntheticMoments
from poseknight_vision.training.settings import Method, TrainingSettings

VERSIONS = 6  # of every real clip
SENSITIVITIES = tuple(TriggerSettings(enter=level, exit=level - 0.2) for level in (0.5, 0.6, 0.7, 0.8, 0.9))


@dataclass(frozen=True)
class Graduate:
    """A trained network, the sensitivity that suited it best on the validation clips, and its score there."""

    network: MotionNetwork
    trigger: TriggerSettings
    validation_f1: float

    @property
    def recogniser(self) -> NetworkRecogniser:
        return NetworkRecogniser(self.network)


def choose_trigger(
    data: ClipWindows, clips: np.ndarray, probabilities: np.ndarray
) -> tuple[TriggerSettings, Reactions]:
    """Every recogniser may pick its own sensitivity, so that none loses only because it is shy."""
    tried = [(settings, react(data, clips, probabilities, settings)) for settings in SENSITIVITIES]
    return max(tried, key=lambda pair: pair[1].macro_f1)


class Classroom:
    def __init__(
        self,
        clips: Sequence[Clip],
        settings: TrainingSettings,
        device: str,
        unlabelled: Sequence[Clip] = (),
        body: str = "tcn",
    ) -> None:
        self.data = ClipWindows(clips)
        self._settings = settings
        self._device = device
        self._unlabelled = list(unlabelled)
        self._body = body
        self._after_synthetic: dict[int, dict] = {}

    @cached_property
    def _real(self) -> RealClips:
        return RealClips(self.data.clips, VERSIONS, seed=0, device=self._device)

    @cached_property
    def _moments(self) -> SyntheticMoments:
        return SyntheticMoments(self._settings.synthetic_recordings, seed=0, device=self._device)

    def teach(self, method: Method, split: Split, seed: int, train: np.ndarray | None = None) -> Graduate:
        """One complete training. ``train`` replaces the split's training clips by a part of them."""
        train = split.train if train is None else train
        torch.manual_seed(seed)
        generator = torch.Generator(self._device).manual_seed(1000 * split.fold + seed)
        network = MotionNetwork(self._body).to(self._device)

        if method.lesson == "synthetic" or not method.real:
            network.load_state_dict(self._graduated_from_synthetic(seed))
        elif method.lesson == "masked":
            learn_to_fill_gaps(network, self._windows_without_labels(split, train), self._settings, generator)
        if method.real:
            self._learn_real_clips(network, method, split, train, generator)
        trigger, reactions = self._validate(network, split)
        return Graduate(network, trigger, reactions.macro_f1)

    def _learn_real_clips(
        self,
        network: MotionNetwork,
        method: Method,
        split: Split,
        train: np.ndarray,
        generator: torch.Generator,
    ) -> None:
        learn_clips(
            network,
            self._real,
            torch.from_numpy(train).to(self._device),
            self._settings,
            generator,
            judge=lambda candidate: self._validate(candidate, split)[1].macro_f1,
            varied=method.varied,
            also=self._moments if method.synthetic else None,
            rate=None if method.lesson == "none" else self._settings.fine_tuning_rate,
        )

    def examine(self, method: Method, folds: Sequence[Split], seed: int, share: float = 1.0) -> Reactions:
        """Train once per fold. Every clip is judged by the network that never saw its person or film.

        ``share`` keeps only a part of the training clips.
        """
        parts = []
        for split in folds:
            train = keep_share(split.train, self.data.clips, share, seed)
            graduate = self.teach(method, split, seed, train)
            parts.append((split.test, self.test(graduate, split.test)))
        return gather(parts)

    def test(self, graduate: Graduate, clips: np.ndarray) -> Reactions:
        return react(self.data, clips, self._ask(graduate.network, clips), graduate.trigger)

    def _ask(self, network: MotionNetwork, clips: np.ndarray) -> np.ndarray:
        return NetworkRecogniser(network).probabilities(self.data.windows[self.data.rows(clips)])

    def _validate(self, network: MotionNetwork, split: Split) -> tuple[TriggerSettings, Reactions]:
        return choose_trigger(self.data, split.validation, self._ask(network, split.validation))

    def _graduated_from_synthetic(self, seed: int) -> dict:
        """The same for every fold, because made-up movements know nothing about any real person."""
        if seed not in self._after_synthetic:
            network = MotionNetwork(self._body).to(self._device)
            generator = torch.Generator(self._device).manual_seed(seed)
            learn_moments(network, self._moments, self._settings, generator)
            self._after_synthetic[seed] = copy.deepcopy(network.state_dict())
        return self._after_synthetic[seed]

    def _windows_without_labels(self, split: Split, train: np.ndarray) -> torch.Tensor:
        """The training clips, and unlabelled clips of people who appear in neither validation nor test."""
        held_out = {
            (self.data.clips[index].dataset, self.data.clips[index].group)
            for index in np.concatenate([split.validation, split.test])
        }
        allowed = [clip for clip in self._unlabelled if (clip.dataset, clip.group) not in held_out]
        windows = [self.data.windows[self.data.rows(train)][::3]]
        if allowed:
            windows.append(ClipWindows(allowed).windows[::3])
        return torch.from_numpy(np.concatenate(windows)).to(self._device)
