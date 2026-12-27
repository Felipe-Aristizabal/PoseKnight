"""The upper-body skeleton that every pose model, every recogniser and the game agree on."""

from enum import IntEnum


class Joint(IntEnum):
    """Left and right are the person's own left and right, not the viewer's."""

    NOSE = 0
    LEFT_SHOULDER = 1
    RIGHT_SHOULDER = 2
    LEFT_ELBOW = 3
    RIGHT_ELBOW = 4
    LEFT_WRIST = 5
    RIGHT_WRIST = 6


JOINT_COUNT = len(Joint)

# Position of each joint above in the output of the pose models.
COCO_INDICES = (0, 5, 6, 7, 8, 9, 10)
BLAZEPOSE_INDICES = (0, 11, 12, 13, 14, 15, 16)

# Which joint each one becomes when the picture is mirrored.
MIRROR = (0, 2, 1, 4, 3, 6, 5)

BONES = (
    (Joint.LEFT_SHOULDER, Joint.RIGHT_SHOULDER),
    (Joint.LEFT_SHOULDER, Joint.LEFT_ELBOW),
    (Joint.LEFT_ELBOW, Joint.LEFT_WRIST),
    (Joint.RIGHT_SHOULDER, Joint.RIGHT_ELBOW),
    (Joint.RIGHT_ELBOW, Joint.RIGHT_WRIST),
)
