using System.Collections.Generic;
using UnityEngine;

namespace PoseKnight.Presentation.World.Environment
{
    /// <summary>
    /// The endless road. The knight stays where they are and the world moves, so distances stay small and
    /// exact however long a run lasts.
    /// </summary>
    public sealed class RoadView : MonoBehaviour
    {
        // The last piece ends behind the painted castle, so nobody sees new ones arrive.
        private const int PiecesAhead = 8;
        // As many behind the knight, because the camera of the menu looks back.
        private const int PiecesBehind = 8;

        private readonly Queue<Transform> _road = new Queue<Transform>();
        private readonly List<Transform> _spare = new List<Transform>();
        private System.Random _random;
        private float _pieceLength;
        private float _front;

        public void Build(IReadOnlyList<GameObject> pieces, float pieceLength, int seed)
        {
            _random = new System.Random(seed);
            _pieceLength = pieceLength;
            int needed = PiecesAhead + PiecesBehind + 1;

            // Enough copies of every piece that a random order never runs out of any of them.
            int copies = Mathf.Max(2, Mathf.CeilToInt((needed + 2f) / pieces.Count) + 1);
            foreach (GameObject piece in pieces)
            {
                for (int i = 0; i < copies; i++)
                {
                    Transform copy = Instantiate(piece, transform).transform;
                    copy.gameObject.SetActive(false);
                    _spare.Add(copy);
                }
            }

            _front = -PiecesBehind * pieceLength;
            while (_road.Count < needed)
            {
                AddPiece();
            }
        }

        public void Advance(float metres)
        {
            _front -= metres;
            foreach (Transform piece in _road)
            {
                piece.localPosition += Vector3.back * metres;
            }

            while (_road.Peek().localPosition.z < -(PiecesBehind + 1) * _pieceLength)
            {
                Transform passed = _road.Dequeue();
                passed.gameObject.SetActive(false);
                _spare.Add(passed);
                AddPiece();
            }
        }

        private void AddPiece()
        {
            int pick = _random.Next(_spare.Count);
            Transform piece = _spare[pick];
            _spare.RemoveAt(pick);
            piece.localPosition = Vector3.forward * _front;
            piece.gameObject.SetActive(true);
            _road.Enqueue(piece);
            _front += _pieceLength;
        }
    }
}
