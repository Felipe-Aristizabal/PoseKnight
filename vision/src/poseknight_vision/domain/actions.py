"""What the player can do."""

from enum import IntEnum


class Action(IntEnum):
    """The order is a contract: network outputs and the game's own enum use the same numbers."""

    IDLE = 0
    SLASH = 1
    BLOCK = 2
    SHOOT = 3


ACTION_COUNT = len(Action)
