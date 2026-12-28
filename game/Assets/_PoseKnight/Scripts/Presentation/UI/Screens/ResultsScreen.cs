using System;
using Coffee.UIExtensions;
using PoseKnight.Domain.Heraldry;
using PoseKnight.Presentation.UI.Components;
using PoseKnight.Presentation.UI.Heraldry;
using PoseKnight.Presentation.UI.Theme;
using PrimeTween;
using TMPro;
using UnityEngine;

namespace PoseKnight.Presentation.UI.Screens
{
    /// <summary>What the player achieved, the arms that were earned with it, and the way back into the next run.</summary>
    public sealed class ResultsScreen : ScreenView
    {
        private const float StampDelay = 0.75f;
        private const float StampSeconds = 0.22f;
        private const float StampFrom = 1.5f;

        [SerializeField] private UiTheme _theme;
        [SerializeField] private TMP_Text _score;
        [SerializeField] private GameObject _record;
        [SerializeField] private Unfurling _recordCloth;
        [SerializeField] private TMP_Text _distance;
        [SerializeField] private TMP_Text _combo;
        [SerializeField] private TMP_Text _bySword;
        [SerializeField] private TMP_Text _byShield;
        [SerializeField] private TMP_Text _byBow;
        [SerializeField] private CoatOfArms _arms;
        [SerializeField] private UIParticle _flecks;
        [SerializeField] private TMP_Text _blazon;
        [SerializeField] private GameButton _again;
        [SerializeField] private GameButton _menu;

        private Sequence _granting;

        public event Action AgainClicked;

        public event Action MenuClicked;

        /// <summary>The moment in which the arms are granted.</summary>
        public event Action ArmsGranted;

        public GameButton Again => _again;

        public void ShowScore(string score)
        {
            _score.text = score;
        }

        public void ShowRecord(bool isRecord)
        {
            _record.SetActive(isRecord);
            if (isRecord)
            {
                _recordCloth.Open();
            }
        }

        public void ShowDetails(string distance, string combo, string bySword, string byShield, string byBow)
        {
            _distance.text = distance;
            _combo.text = combo;
            _bySword.text = bySword;
            _byShield.text = byShield;
            _byBow.text = byBow;
        }

        public void ShowBlazon(string blazon)
        {
            _blazon.text = blazon;
        }

        /// <summary>Stamps the coat of arms onto the page.</summary>
        public void Grant(Arms arms)
        {
            _arms.Show(arms, _theme.Of);
            Transform shield = _arms.transform;
            _granting.Stop();
            shield.localScale = Vector3.zero;
            _granting = Sequence.Create()
                .ChainDelay(StampDelay)
                .ChainCallback(shield, place => place.localScale = Vector3.one * StampFrom)
                .Chain(Tween.Scale(shield, StampFrom, 1f, StampSeconds, Ease.InQuad))
                .ChainCallback(this, screen => screen.Stamp())
                .Chain(Tween.PunchScale(shield, Vector3.one * -0.08f, 0.25f));
        }

        private void Stamp()
        {
            _flecks.Play();
            ArmsGranted?.Invoke();
        }

        private void Awake()
        {
            _again.Clicked += () => AgainClicked?.Invoke();
            _menu.Clicked += () => MenuClicked?.Invoke();
        }

        // Whoever runs again at once hears no stamp on the road.
        private void OnDisable()
        {
            _granting.Stop();
        }
    }
}
