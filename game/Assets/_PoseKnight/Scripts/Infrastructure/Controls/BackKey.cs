using System;
using UnityEngine.InputSystem;

namespace PoseKnight.Infrastructure.Controls
{
    /// <summary>One step back: Escape, or the start button of a gamepad.</summary>
    public sealed class BackKey : IDisposable
    {
        private readonly InputAction _back = new InputAction("Back", InputActionType.Button);

        public BackKey()
        {
            _back.AddBinding("<Keyboard>/escape");
            _back.AddBinding("<Gamepad>/start");
            _back.Enable();
        }

        public bool WasPressed => _back.WasPressedThisFrame();

        public void Dispose()
        {
            _back.Dispose();
        }
    }
}
