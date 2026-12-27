"""One movement of the player must become exactly one event in the game."""

import numpy as np

from poseknight_vision.domain.actions import Action
from poseknight_vision.recognition.trigger import ActionTrigger, TriggerSettings, fire

RATE = 30.0
REST = (Action.IDLE, 0.9, 10)
SWING = (Action.SLASH, 0.9, 6)


def rows(*parts: tuple[Action, float, int]) -> np.ndarray:
    """Probability rows from (action, its probability, how many samples)."""
    result = []
    for action, probability, count in parts:
        row = np.full(4, (1 - probability) / 3)
        row[action] = probability
        result += [row] * count
    return np.array(result)


def events(*parts: tuple[Action, float, int], settings: TriggerSettings | None = None) -> list[Action]:
    probabilities = rows(*parts)
    return [event.action for event in fire(np.arange(len(probabilities)) / RATE, probabilities, settings)]


def test_one_swing_is_one_event():
    assert events(REST, SWING, REST) == [Action.SLASH]


def test_a_single_flicker_is_ignored():
    assert events(REST, (Action.SLASH, 0.95, 1), REST) == []


def test_two_swings_are_two_events():
    assert events(REST, SWING, REST, SWING, REST) == [Action.SLASH, Action.SLASH]


def test_a_dip_above_the_exit_level_does_not_fire_twice():
    assert events(SWING, (Action.SLASH, 0.45, 10), SWING) == [Action.SLASH]


def test_events_cannot_follow_faster_than_the_pause_allows():
    swing, gap = (Action.SLASH, 0.9, 3), (Action.IDLE, 0.9, 1)
    assert events(swing, gap, swing) == [Action.SLASH]
    assert events(swing, gap, swing, settings=TriggerSettings(rearm=0.0)) == [Action.SLASH, Action.SLASH]


def test_shield_stays_up_until_the_arms_come_down():
    trigger, held = ActionTrigger(), []
    raised, sinking, down = (Action.BLOCK, 0.9, 10), (Action.BLOCK, 0.45, 5), (Action.IDLE, 0.9, 2)
    for index, row in enumerate(rows(raised, sinking, down)):
        trigger.update(index / RATE, row)
        held.append(trigger.is_blocking)
    assert held == [False] + [True] * 14 + [False] * 2
