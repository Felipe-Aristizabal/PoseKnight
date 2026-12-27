"""Movements that nobody had to perform.

No public dataset shows people fighting with an invisible sword, shield and bow in front of a webcam. This
module makes such recordings up. A body with two-part arms follows short movement scripts, a virtual camera
films it, and the result gets the mistakes a real pose model makes: jitter, lost hands, uneven frame rates.
Unlike a labelled video clip, every moment of a made-up recording has an exact label.
"""

from __future__ import annotations

from dataclasses import replace

import numpy as np

from poseknight_vision.motion.synthetic.body import Body
from poseknight_vision.motion.synthetic.performance import UNSURE, perform
from poseknight_vision.motion.synthetic.scripts import HOMES, Move, Script, near, random_moves, stay
from poseknight_vision.motion.synthetic.webcam import Camera, SyntheticMotion, record

__all__ = ["UNSURE", "SyntheticMotion", "make_motion"]


def make_motion(
    rng: np.random.Generator, script: Script | None = None, movements: int = 4
) -> SyntheticMotion:
    """One recording: a random session, or a single given movement between two rests."""
    body = Body.random(rng)
    if script is None:
        moves = random_moves(rng, body, movements)
    else:
        home = (near(rng, *HOMES[0][0], 0.03), near(rng, *HOMES[0][1], 0.03))
        moves = [*stay(rng, body, home), *script(rng, body, home), Move(0.4, *home), Move(0.3, *home)]
    motion = record(perform(moves, body, rng), Camera.random(rng), rng)
    return replace(motion, track=motion.track.mirrored()) if rng.random() < 0.5 else motion
