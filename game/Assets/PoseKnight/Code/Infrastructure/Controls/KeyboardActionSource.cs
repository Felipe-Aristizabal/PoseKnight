using System;
using PoseKnight.Application.Ports;
using PoseKnight.Domain.Actions;
using UnityEngine.InputSystem;

namespace PoseKnight.Infrastructure.Controls
{
    /// <summary>Plays the game without a camera: for tests, and for people who cannot use one.</summary>
    public sealed class KeyboardActionSource : IActionSource, IDisposable
    {
        private readonly InputAction _slash = Button("Slash", "<Keyboard>/j", "<Keyboard>/leftArrow", "<Gamepad>/buttonWest");
        private readonly InputAction _block = Button("Block", "<Keyboard>/k", "<Keyboard>/downArrow", "<Gamepad>/buttonSouth");
        private readonly InputAction _shoot = Button("Shoot", "<Keyboard>/l", "<Keyboard>/rightArrow", "<Gamepad>/buttonEast");

        public ActionReading Read()
        {
            return new ActionReading(Started(), _block.IsPressed());
        }

        public void Dispose()
        {
            _slash.Dispose();
            _block.Dispose();
            _shoot.Dispose();
        }

        private PlayerAction Started()
        {
            if (_slash.WasPressedThisFrame())
            {
                return PlayerAction.Slash;
            }

            if (_block.WasPressedThisFrame())
            {
                return PlayerAction.Block;
            }

            return _shoot.WasPressedThisFrame() ? PlayerAction.Shoot : PlayerAction.Idle;
        }

        private static InputAction Button(string name, params string[] bindings)
        {
            var action = new InputAction(name, InputActionType.Button);
            foreach (string binding in bindings)
            {
                action.AddBinding(binding);
            }

            action.Enable();
            return action;
        }
    }
}
