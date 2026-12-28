using System;
using PoseKnight.Application.Recognition;
using PoseKnight.Domain.Actions;
using PoseKnight.Presentation.UI.Heraldry;
using PoseKnight.Presentation.UI.Theme;
using TMPro;
using UnityEngine;

namespace PoseKnight.Presentation.UI.Components
{
    /// <summary>
    /// The standard beside the game, on which the camera paints the player as a knight. The cloth takes the colour of the
    /// move that was recognised and the signs below fill up with pigment. Players trust a camera only if they can see what
    /// it sees.
    /// </summary>
    public sealed class CameraPanel : MonoBehaviour
    {
        private const float FollowSpeed = 5f;

        [SerializeField] private UiTheme _theme;
        [SerializeField] private ClothGraphic _cloth;
        [SerializeField] private TMP_Text _word;
        [Tooltip("Player and armour. It follows the shoulders, so that the player always stands in the middle.")]
        [SerializeField] private RectTransform _stage;
        [SerializeField] private PaintedPlayer _player;
        [SerializeField] private KnightFigure _armour;
        [SerializeField] private SignMeter[] _signs;
        [SerializeField] private GameObject _whileOn;
        [SerializeField] private GameObject _whileOff;
        [SerializeField] private KnightFigure _emptyArmour;
        [SerializeField] private GameButton _turnOn;
        [SerializeField] private GameButton _turnOff;

        private readonly SteadyBody _body = new SteadyBody();

        public event Action TurnOnClicked;

        public event Action TurnOffClicked;

        public void ShowOff(bool canTurnOn)
        {
            _whileOn.SetActive(false);
            _whileOff.SetActive(true);
            _turnOn.gameObject.SetActive(canTurnOn);
            _emptyArmour.ShowEmpty();
            _body.Forget();
            _player.Hide();
            _armour.Hide();
        }

        public void ShowOn()
        {
            _whileOn.SetActive(true);
            _whileOff.SetActive(false);
        }

        /// <summary>The player as the camera sees them, painted, in a helm and with golden arms.</summary>
        public void ShowPlayer(
            Texture picture, Texture silhouette, ReadOnlySpan<JointPoint> joints, JointPoint head, bool mirrored)
        {
            _body.Follow(joints, head, Time.unscaledDeltaTime);
            joints = _body.Joints;
            float shape = (float)picture.width / picture.height;
            _player.Show(picture, silhouette, joints, mirrored);
            _armour.Show(joints, _body.Head, shape, mirrored);
            float shoulders = (joints[(int)BodyJoint.LeftShoulder].X + joints[(int)BodyJoint.RightShoulder].X) * 0.5f;
            Follow((shoulders - (shape * 0.5f)) * (mirrored ? 1f : -1f) * _stage.rect.height);
        }

        /// <summary>An empty suit of armour, as long as nobody stands in front of the camera.</summary>
        public void ShowNobody()
        {
            _body.Forget();
            _player.Hide();
            _armour.ShowEmpty();
            Follow(0f);
        }

        /// <summary>Gives the cloth the colour and the pattern of a move.</summary>
        public void ShowAction(PlayerAction action, string word)
        {
            _theme.Dress(_cloth, action);
            _word.text = word;
        }

        public void ShowProbabilities(ReadOnlySpan<float> probabilities)
        {
            foreach (SignMeter sign in _signs)
            {
                sign.Show(probabilities[(int)sign.Action]);
            }
        }

        /// <summary>The switch would only be in the way during a run.</summary>
        public void ShowSwitch(bool isVisible)
        {
            _turnOff.gameObject.SetActive(isVisible);
        }

        private void Follow(float place)
        {
            float now = Mathf.Lerp(_stage.anchoredPosition.x, place, 1f - Mathf.Exp(-FollowSpeed * Time.unscaledDeltaTime));
            _stage.anchoredPosition = new Vector2(now, _stage.anchoredPosition.y);
        }

        private void Awake()
        {
            _turnOn.Clicked += () => TurnOnClicked?.Invoke();
            _turnOff.Clicked += () => TurnOffClicked?.Invoke();
        }
    }
}
