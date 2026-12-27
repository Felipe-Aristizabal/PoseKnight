using System;
using PoseKnight.Presentation.Ui.Heraldry;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Theme
{
    /// <summary>
    /// How a move is shown everywhere: by a colour, by a shape and by the direction of its lines. Players who cannot tell
    /// the colours apart still have two other ways to know which move is meant.
    /// </summary>
    [Serializable]
    public sealed class ActionLook
    {
        [SerializeField] private Sprite _sign;
        [SerializeField] private Sprite _engraving;
        [SerializeField] private Pigment _field;
        [SerializeField] private Pigment _weave;
        [SerializeField] private ClothPattern _pattern;

        /// <summary>The coloured sign. A knight who does nothing yet has the helm.</summary>
        public Sprite Sign => _sign;

        /// <summary>The same sign in black and white, as engravers printed it. The helm has none.</summary>
        public Sprite Engraving => _engraving;

        public Pigment Field => _field;

        public Pigment Weave => _weave;

        public ClothPattern Pattern => _pattern;
    }
}
