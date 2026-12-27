using UnityEngine;

namespace PoseKnight.Presentation.UI.Heraldry
{
    /// <summary>
    /// The one wind that moves every cloth of the interface. The faster the knight runs, the stronger it blows.
    /// It uses unscaled time, so the banners of the pause screen keep moving.
    /// </summary>
    public sealed class Wind : MonoBehaviour
    {
        private const float FullTurn = 2000f * Mathf.PI;

        private static readonly int WindId = Shader.PropertyToID("_Wind");
        private static float _travelled;
        private static float _strength = 1f;

        [SerializeField] private float _calm = 1.5f;
        [SerializeField] private float _storm = 5.5f;

        /// <summary>0 = standing still, 1 = as fast as the knight can run.</summary>
        public float Speed { get; set; }

        /// <summary>How far a point of a cloth has moved sideways. The same sum as in Cloth.hlsl.</summary>
        /// <param name="along">Distance from where the cloth is fastened.</param>
        /// <param name="size">Size of the waves of this cloth.</param>
        /// <param name="shift">Keeps two cloths from moving in step.</param>
        public static float Sideways(float along, float size, float shift)
        {
            float hold = Mathf.Clamp01(along / 240f);
            float wave = (along * 0.0165f) - _travelled + shift;
            float swell = (along * 0.0071f) - (_travelled * 0.57f) + (shift * 1.7f);
            return ((Mathf.Sin(wave) * 0.62f) + (Mathf.Sin(swell) * 0.38f)) * hold * size * _strength;
        }

        public static void Blow(float travelled, float strength)
        {
            _travelled = travelled;
            _strength = strength;
            Shader.SetGlobalVector(WindId, new Vector4(travelled, strength, 0f, 0f));
        }

        private void Update()
        {
            float pace = Mathf.Lerp(_calm, _storm, Speed);
            Blow(
                Mathf.Repeat(_travelled + (pace * Time.unscaledDeltaTime), FullTurn),
                Mathf.MoveTowards(_strength, 1f + (0.5f * Speed), Time.unscaledDeltaTime));
        }
    }
}
