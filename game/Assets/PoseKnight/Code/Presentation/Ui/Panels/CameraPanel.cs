using System;
using PoseKnight.Application.Recognition;
using PoseKnight.Presentation.Ui.Parts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.Ui.Panels
{
    /// <summary>
    /// Always beside the game: the camera picture, the body points in it, and what the recogniser makes of
    /// them. Players trust a camera control only if they can see what it sees.
    /// </summary>
    public sealed class CameraPanel : MonoBehaviour
    {
        [SerializeField] private RectTransform _mirror;
        [SerializeField] private RawImage _picture;
        [SerializeField] private AspectRatioFitter _shape;
        [SerializeField] private SkeletonGraphic _skeleton;
        [SerializeField] private GameObject _offNote;
        [SerializeField] private TMP_Text _offText;
        [SerializeField] private TMP_Text _status;
        [SerializeField] private GameObject _offControls;
        [SerializeField] private GameObject _onControls;
        [SerializeField] private ActionMeter[] _meters;
        [SerializeField] private TMP_Text _hint;
        [SerializeField] private GameButton _turnOn;
        [SerializeField] private GameButton _turnOff;

        public event Action TurnOnClicked;

        public event Action TurnOffClicked;

        public void ShowOff(string reason, bool canTurnOn)
        {
            _offText.text = reason;
            _offNote.SetActive(true);
            _offControls.SetActive(true);
            _onControls.SetActive(false);
            _picture.enabled = false;
            _turnOn.gameObject.SetActive(canTurnOn);
            _skeleton.Clear();
            _status.text = string.Empty;
            ShowHint(string.Empty, Color.white);
        }

        public void ShowOn()
        {
            _offNote.SetActive(false);
            _offControls.SetActive(false);
            _onControls.SetActive(true);
            _picture.enabled = true;
        }

        public void ShowPicture(Texture picture, bool isMirrored)
        {
            _picture.texture = picture;
            _shape.aspectRatio = (float)picture.width / picture.height;
            _mirror.localScale = new Vector3(isMirrored ? -1f : 1f, 1f, 1f);
        }

        public void ShowBody(ReadOnlySpan<JointPoint> joints, float pictureAspect)
        {
            _skeleton.Show(joints, pictureAspect);
        }

        public void HideBody()
        {
            _skeleton.Clear();
        }

        public void ShowStatus(string status)
        {
            _status.text = status;
        }

        public void ShowProbabilities(ReadOnlySpan<float> probabilities)
        {
            foreach (ActionMeter meter in _meters)
            {
                meter.Show(probabilities[(int)meter.Action]);
            }
        }

        public void ShowHint(string hint, Color color)
        {
            _hint.text = hint;
            _hint.color = color;
        }

        private void Awake()
        {
            _turnOn.Clicked += () => TurnOnClicked?.Invoke();
            _turnOff.Clicked += () => TurnOffClicked?.Invoke();
        }
    }
}
