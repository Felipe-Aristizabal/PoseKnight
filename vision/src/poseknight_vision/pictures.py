"""Pictures are always arrays of rows, columns and red, green, blue."""

from __future__ import annotations

import cv2
import numpy as np


def decode(data: np.ndarray) -> np.ndarray:
    """The picture in a JPEG or PNG file that was read into memory."""
    picture = cv2.imdecode(data, cv2.IMREAD_COLOR_RGB)
    if picture is None:
        raise ValueError("this is not a picture")
    return picture


def as_jpeg(picture: np.ndarray, quality: int) -> np.ndarray:
    _, data = cv2.imencode(
        ".jpg", cv2.cvtColor(picture, cv2.COLOR_RGB2BGR), [cv2.IMWRITE_JPEG_QUALITY, quality]
    )
    return data
