using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace PoseKnight.Tests.PlayMode.Support
{
    /// <summary>A keyboard that only the test can type on. The real one is out of the game while a test runs.</summary>
    public sealed class VirtualKeyboard
    {
        private readonly InputTestFixture _input = new InputTestFixture();
        private readonly HashSet<Key> _held = new HashSet<Key>();
        private readonly Keyboard _keyboard;

        public VirtualKeyboard()
        {
            _input.Setup();
            _keyboard = InputSystem.AddDevice<Keyboard>();
        }

        public void Unplug()
        {
            _input.TearDown();
        }

        // The game reads its keys once per frame, so a key takes effect in the frame that follows.
        public void Press(Key key)
        {
            _held.Add(key);
            Send();
        }

        public void Release(Key key)
        {
            _held.Remove(key);
            Send();
        }

        public IEnumerator Tap(Key key)
        {
            Press(key);
            yield return null;
            yield return null;
            Release(key);
            yield return null;
            yield return null;
        }

        private void Send()
        {
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(_held.ToArray()));
        }
    }
}
