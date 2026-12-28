using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using PoseKnight.Application.Navigation;
using PoseKnight.Application.Ports;
using PoseKnight.Tests.PlayMode.Support;
using PoseKnight.Vision.Webcam;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;
using UnityEngine.UI;
using VContainer;

namespace PoseKnight.Tests.PlayMode
{
    /// <summary>
    /// The whole way from a picture to a move, as the pictures of a webcam go. Two photographs of the Olympic Games
    /// of 1908 stand in front of the camera: the champion, who draws her bow, and an archer who rests on his.
    /// </summary>
    [UnityPlatform(RuntimePlatform.WindowsEditor, RuntimePlatform.OSXEditor, RuntimePlatform.LinuxEditor)]
    public sealed class CameraTests : RunningGame
    {
        private PictureCamera _camera;

        [UnityTest]
        public IEnumerator TheCameraIsOffUntilThePlayerTurnsItOn()
        {
            Assert.That(_camera.State, Is.EqualTo(CameraState.Off));

            yield return Keyboard.Tap(Key.Enter);
            yield return Until(() => Flow.State == GameState.Running, "the run", 5f);
            yield return Seconds(1f);
            Assert.That(_camera.State, Is.EqualTo(CameraState.Off));

            Pages.Standard.GetComponentsInChildren<Button>().Single().onClick.Invoke();
            Assert.That(_camera.State, Is.EqualTo(CameraState.On));
        }

        [UnityTest]
        public IEnumerator OnlyTheArcherWhoDrawsTheBowShoots()
        {
            _camera.Picture = Photograph("archer_drawing");
            _camera.TurnOn(string.Empty);
            yield return Until(() => StandardSays("action.shoot"), "the bow to be recognised");

            _camera.Picture = Texture2D.grayTexture;
            yield return Until(() => StandardSays("camera.nobody"), "the archer to be gone");

            _camera.Picture = Photograph("archer_resting");
            yield return Until(() => StandardSays("camera.ready"), "the second archer to be seen");
            for (float seen = 0f; seen < 3f; seen += Time.deltaTime)
            {
                Assert.That(StandardSays("camera.ready"), "A calm player must not trigger anything.");
                yield return null;
            }
        }

        protected override void Replace(IContainerBuilder parts)
        {
            _camera = new PictureCamera();
            parts.RegisterInstance(_camera).As<IPlayerCamera, ICameraSwitch, IPictureSource>();
        }

        private static Texture2D Photograph(string name)
        {
            string folder = Path.Combine(UnityEngine.Application.dataPath, "_PoseKnight", "Tests", "PlayMode", "Fixtures");
            var photograph = new Texture2D(2, 2, TextureFormat.RGB24, false);
            photograph.LoadImage(File.ReadAllBytes(Path.Combine(folder, name + ".jpg")));
            return photograph;
        }

        private bool StandardSays(string word)
        {
            string text = Game.Resolve<ITranslator>().Text(word);
            return Pages.Standard.GetComponentsInChildren<TMP_Text>().Any(line => line.text == text);
        }
    }
}
