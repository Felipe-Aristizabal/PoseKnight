using UnityEngine;

namespace PoseKnight.Presentation.World.Effects
{
    /// <summary>Turns a thing around, for example the bolt of a mage.</summary>
    public sealed class Spin : MonoBehaviour
    {
        [SerializeField] private Vector3 _degreesPerSecond = new Vector3(210f, 340f, 160f);

        private void Update()
        {
            transform.Rotate(_degreesPerSecond * Time.deltaTime, Space.Self);
        }
    }
}
