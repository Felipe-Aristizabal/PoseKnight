using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PoseKnight.Infrastructure.Controls
{
    /// <summary>Hides the mouse pointer while nobody moves it, because players stand two metres away from the mouse.</summary>
    public sealed class ShyPointer : IDisposable
    {
        private const float PatienceSeconds = 2f;

        private float _still;

        public void Tick(float deltaSeconds)
        {
            bool moves = Mouse.current != null && Mouse.current.delta.ReadValue() != Vector2.zero;
            _still = moves ? 0f : _still + deltaSeconds;
            Cursor.visible = _still < PatienceSeconds;
        }

        public void Dispose()
        {
            Cursor.visible = true;
        }
    }
}
