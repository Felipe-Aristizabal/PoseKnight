using System;

namespace PoseKnight.Application.Recognition
{
    /// <summary>
    /// The last 1.3 seconds of movement, independent of camera and body size: what every recogniser reads.
    /// The study computes the same numbers in Python (motion/window.py) and a test compares the two.
    /// </summary>
    public sealed class MotionWindow
    {
        public const int JointCount = 7;
        public const int Samples = 40;
        public const int SamplesPerSecond = 30;
        public const int Channels = 3 * JointCount;

        /// <summary>How many numbers a window has: all samples of the first channel, then of the second...</summary>
        public const int Length = Channels * Samples;

        // A player who turns sideways, like an archer, shows almost no shoulder width. The distance from
        // nose to shoulders hardly changes then.
        private const float NoseToShoulderWidth = 1.4f;
        private const float SmallestScale = 1e-3f;
        private const int Capacity = 256;

        private readonly double[] _times = new double[Capacity];
        private readonly JointPoint[] _joints = new JointPoint[Capacity * JointCount];
        private readonly JointPoint[] _resampled = new JointPoint[Samples * JointCount];
        private readonly float[] _scales = new float[Samples];

        private int _oldest;
        private int _count;

        /// <summary>Remembers the body of one camera picture. Pictures have to come in order.</summary>
        public void Add(double time, ReadOnlySpan<JointPoint> joints)
        {
            if (joints.Length != JointCount)
            {
                throw new ArgumentException("A body has seven joints.", nameof(joints));
            }

            if (_count > 0 && time <= _times[Slot(_count - 1)])
            {
                return;
            }

            if (_count == Capacity)
            {
                _oldest = (_oldest + 1) % Capacity;
                _count--;
            }

            int slot = Slot(_count);
            _times[slot] = time;
            joints.CopyTo(_joints.AsSpan(slot * JointCount, JointCount));
            _count++;
        }

        public void Clear()
        {
            _oldest = 0;
            _count = 0;
        }

        /// <summary>Writes the window that ends at <paramref name="newest"/> seconds.</summary>
        public void Write(double newest, Span<float> window)
        {
            if (_count == 0)
            {
                throw new InvalidOperationException("Nothing was seen yet.");
            }

            Resample(newest);
            float scale = Math.Max(MedianScale(), SmallestScale);

            for (int sample = 0; sample < Samples; sample++)
            {
                ReadOnlySpan<JointPoint> body = _resampled.AsSpan(sample * JointCount, JointCount);
                JointPoint left = body[(int)BodyJoint.LeftShoulder];
                JointPoint right = body[(int)BodyJoint.RightShoulder];
                float originX = (left.X + right.X) / 2f;
                float originY = (left.Y + right.Y) / 2f;

                for (int joint = 0; joint < JointCount; joint++)
                {
                    window[(2 * joint * Samples) + sample] = (body[joint].X - originX) / scale;
                    window[(((2 * joint) + 1) * Samples) + sample] = (body[joint].Y - originY) / scale;
                    window[(((2 * JointCount) + joint) * Samples) + sample] = body[joint].Visibility;
                }
            }
        }

        /// <summary>Position of a joint in the window at one sample.</summary>
        public static (float X, float Y) At(ReadOnlySpan<float> window, BodyJoint joint, int sample)
        {
            int channel = 2 * (int)joint;
            return (window[(channel * Samples) + sample], window[((channel + 1) * Samples) + sample]);
        }

        // Cameras are never quite on time, so the body is read at 40 exact moments between their pictures.
        // Before the first and after the last picture, that picture holds.
        private void Resample(double newest)
        {
            int upper = 0;
            for (int sample = 0; sample < Samples; sample++)
            {
                double moment = newest - ((Samples - 1 - sample) / (double)SamplesPerSecond);
                while (upper < _count - 1 && _times[Slot(upper)] < moment)
                {
                    upper++;
                }

                int after = Slot(upper);
                int before = Slot(Math.Max(upper - 1, 0));
                double span = _times[after] - _times[before];
                double weight = span > 0 ? Math.Clamp((moment - _times[before]) / span, 0.0, 1.0) : 1.0;

                for (int joint = 0; joint < JointCount; joint++)
                {
                    _resampled[(sample * JointCount) + joint] = JointPoint.Lerp(
                        _joints[(before * JointCount) + joint],
                        _joints[(after * JointCount) + joint],
                        (float)weight);
                }
            }
        }

        private float MedianScale()
        {
            for (int sample = 0; sample < Samples; sample++)
            {
                ReadOnlySpan<JointPoint> body = _resampled.AsSpan(sample * JointCount, JointCount);
                JointPoint nose = body[(int)BodyJoint.Nose];
                JointPoint left = body[(int)BodyJoint.LeftShoulder];
                JointPoint right = body[(int)BodyJoint.RightShoulder];
                float width = Distance(left.X, left.Y, right.X, right.Y);
                float height = Distance(nose.X, nose.Y, (left.X + right.X) / 2f, (left.Y + right.Y) / 2f);
                _scales[sample] = Math.Max(width, NoseToShoulderWidth * height);
            }

            Array.Sort(_scales);
            return (_scales[(Samples / 2) - 1] + _scales[Samples / 2]) / 2f;
        }

        private int Slot(int position)
        {
            return (_oldest + position) % Capacity;
        }

        private static float Distance(float x1, float y1, float x2, float y2)
        {
            float x = x1 - x2;
            float y = y1 - y2;
            return (float)Math.Sqrt((x * x) + (y * y));
        }
    }
}
