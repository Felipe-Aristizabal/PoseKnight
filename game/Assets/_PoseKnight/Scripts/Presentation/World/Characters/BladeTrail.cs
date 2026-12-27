using UnityEngine;

namespace PoseKnight.Presentation.World.Characters
{
    /// <summary>The sweep of a sword as one painted surface behind the blade.</summary>
    [RequireComponent(typeof(MeshFilter))]
    public sealed class BladeTrail : MonoBehaviour
    {
        private const int Moments = 16;
        private const int Lines = 3;
        private const float LifeSeconds = 0.13f;

        [SerializeField] private Transform _blade;
        [SerializeField] private float _low = 0.35f;
        [SerializeField] private float _high = 1.2f;
        [SerializeField] private Color _inner = Color.red;
        [SerializeField] private Color _outer = Color.white;

        private readonly Vector3[] _lows = new Vector3[Moments];
        private readonly Vector3[] _highs = new Vector3[Moments];
        private readonly float[] _times = new float[Moments];
        private readonly Vector3[] _corners = new Vector3[Moments * Lines];
        private Mesh _mesh;
        private int _count;
        private float _end;

        /// <summary>Follows the blade for a moment.</summary>
        public void Follow(float seconds)
        {
            _count = 0;
            _end = Time.time + seconds;
        }

        private void Awake()
        {
            _mesh = new Mesh { name = "Blade trail" };
            _mesh.MarkDynamic();
            var colors = new Color[Moments * Lines];
            var triangles = new int[(Moments - 1) * (Lines - 1) * 6];
            int next = 0;
            for (int i = 0; i < Moments; i++)
            {
                for (int line = 0; line < Lines; line++)
                {
                    int corner = (i * Lines) + line;
                    colors[corner] = (line == 0 ? _inner : _outer).linear;
                    if (i == Moments - 1 || line == Lines - 1)
                    {
                        continue;
                    }

                    foreach (int offset in new[] { 0, 1, Lines + 1, 0, Lines + 1, Lines })
                    {
                        triangles[next++] = corner + offset;
                    }
                }
            }

            _mesh.vertices = _corners;
            _mesh.colors = colors;
            _mesh.triangles = triangles;
            _mesh.bounds = new Bounds(Vector3.up, Vector3.one * 8f);
            GetComponent<MeshFilter>().sharedMesh = _mesh;
        }

        private void OnDestroy()
        {
            Destroy(_mesh);
        }

        // After the animator, so that the surface starts exactly at the blade.
        private void LateUpdate()
        {
            if (_count == 0 && Time.time > _end)
            {
                return;
            }

            if (Time.time <= _end)
            {
                Remember();
            }

            Draw();
        }

        private void Remember()
        {
            _count = Mathf.Min(_count + 1, Moments);
            for (int i = _count - 1; i > 0; i--)
            {
                _lows[i] = _lows[i - 1];
                _highs[i] = _highs[i - 1];
                _times[i] = _times[i - 1];
            }

            _lows[0] = transform.InverseTransformPoint(_blade.TransformPoint(Vector3.up * _low));
            _highs[0] = transform.InverseTransformPoint(_blade.TransformPoint(Vector3.up * _high));
            _times[0] = Time.time;
        }

        // The oldest part closes toward the path of the point. What is not used yet collapses into one place.
        private void Draw()
        {
            bool isVisible = false;
            for (int i = 0; i < Moments; i++)
            {
                int moment = Mathf.Min(i, _count - 1);
                float age = Mathf.Clamp01((Time.time - _times[moment]) / LifeSeconds);
                isVisible |= age < 1f;
                Vector3 low = Vector3.Lerp(_lows[moment], _highs[moment], age);
                _corners[i * Lines] = low;
                _corners[(i * Lines) + 1] = Vector3.Lerp(low, _highs[moment], 0.55f);
                _corners[(i * Lines) + 2] = _highs[moment];
            }

            _mesh.vertices = _corners;
            _mesh.RecalculateNormals();
            if (!isVisible)
            {
                _count = 0;
            }
        }
    }
}
