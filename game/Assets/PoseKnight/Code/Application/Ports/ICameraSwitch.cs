using System;
using System.Collections.Generic;

namespace PoseKnight.Application.Ports
{
    /// <summary>The camera only ever starts because the player asked for it.</summary>
    public interface ICameraSwitch
    {
        event Action<CameraState> StateChanged;

        CameraState State { get; }

        IReadOnlyList<string> Names { get; }

        /// <summary>Uses the system's first camera if the name is empty or no longer there.</summary>
        void TurnOn(string name);

        void TurnOff();
    }
}
