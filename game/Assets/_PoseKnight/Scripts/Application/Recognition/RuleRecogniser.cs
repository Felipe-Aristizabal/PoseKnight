using System;
using PoseKnight.Domain.Actions;

namespace PoseKnight.Application.Recognition
{
    /// <summary>
    /// The recogniser a programmer would write in an afternoon: thresholds on distances and speeds. It is the
    /// baseline of the study, and players can switch to it in the settings to feel the difference.
    /// </summary>
    public sealed class RuleRecogniser : IRecogniser
    {
        private const int SwingSamples = 9;
        private const int HoldSamples = 6;
        private const int Newest = MotionWindow.Samples - 1;
        private const float ChinBelowNose = 0.75f;
        private const float Sure = 0.91f;
        private const float Unsure = 0.03f;

        private readonly RuleThresholds _limits;

        public RuleRecogniser(RuleThresholds limits, TriggerSettings trigger)
        {
            _limits = limits ?? throw new ArgumentNullException(nameof(limits));
            Trigger = trigger;
        }

        public TriggerSettings Trigger { get; }

        public void Recognise(ReadOnlySpan<float> window, Span<float> probabilities)
        {
            probabilities.Fill(Unsure);
            probabilities[(int)Choose(window)] = Sure;
        }

        // The rarest pose wins: archers also move fast, and swings pass through the guard.
        private PlayerAction Choose(ReadOnlySpan<float> window)
        {
            if (Shoots(window, BodyJoint.LeftWrist, BodyJoint.LeftShoulder, BodyJoint.RightWrist)
                || Shoots(window, BodyJoint.RightWrist, BodyJoint.RightShoulder, BodyJoint.LeftWrist))
            {
                return PlayerAction.Shoot;
            }

            if (Slashes(window, BodyJoint.LeftWrist) || Slashes(window, BodyJoint.RightWrist))
            {
                return PlayerAction.Slash;
            }

            return Blocks(window) ? PlayerAction.Block : PlayerAction.Idle;
        }

        /// <summary>One hand covers a long way in a short time.</summary>
        private bool Slashes(ReadOnlySpan<float> window, BodyJoint hand)
        {
            (float x, float y) = MotionWindow.At(window, hand, Newest);
            for (int back = 1; back < SwingSamples; back++)
            {
                (float fromX, float fromY) = MotionWindow.At(window, hand, Newest - back);
                float length = Length(x - fromX, y - fromY);
                float speed = length * MotionWindow.SamplesPerSecond / back;
                bool rises = fromY - y > _limits.SwingRise * length;
                if (length > _limits.SwingLength && speed > _limits.SwingSpeed && !rises)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Both forearms are up in front of the chest, and stay there.</summary>
        private bool Blocks(ReadOnlySpan<float> window)
        {
            float raised = 0f;
            for (int sample = Newest - HoldSamples + 1; sample <= Newest; sample++)
            {
                (float leftX, float leftY) = MotionWindow.At(window, BodyJoint.LeftWrist, sample);
                (float rightX, float rightY) = MotionWindow.At(window, BodyJoint.RightWrist, sample);
                if (Math.Abs(leftY) >= _limits.GuardHeight
                    || Math.Abs(rightY) >= _limits.GuardHeight
                    || Length(leftX - rightX, leftY - rightY) >= _limits.GuardWidth)
                {
                    return false;
                }

                raised += MotionWindow.At(window, BodyJoint.LeftElbow, sample).Y - leftY;
                raised += MotionWindow.At(window, BodyJoint.RightElbow, sample).Y - rightY;
            }

            return raised / (2 * HoldSamples) > _limits.GuardForearm
                && IsCalm(window, BodyJoint.LeftWrist)
                && IsCalm(window, BodyJoint.RightWrist);
        }

        private bool IsCalm(ReadOnlySpan<float> window, BodyJoint hand)
        {
            (float x, float y) = MotionWindow.At(window, hand, Newest);
            (float fromX, float fromY) = MotionWindow.At(window, hand, Newest - HoldSamples + 1);
            return Length(x - fromX, y - fromY) < _limits.GuardTravel;
        }

        /// <summary>One arm is stretched out at shoulder height while the other hand is at the chin.</summary>
        private bool Shoots(ReadOnlySpan<float> window, BodyJoint bowHand, BodyJoint shoulder, BodyJoint stringHand)
        {
            for (int sample = Newest - HoldSamples + 1; sample <= Newest; sample++)
            {
                (float bowX, float bowY) = MotionWindow.At(window, bowHand, sample);
                (float shoulderX, float shoulderY) = MotionWindow.At(window, shoulder, sample);
                (float stringX, float stringY) = MotionWindow.At(window, stringHand, sample);
                (float noseX, float noseY) = MotionWindow.At(window, BodyJoint.Nose, sample);
                if (Length(bowX - shoulderX, bowY - shoulderY) <= _limits.BowReach
                    || Math.Abs(bowY - shoulderY) >= _limits.BowHeight
                    || Length(stringX - noseX, stringY - (noseY * ChinBelowNose)) >= _limits.ChinDistance)
                {
                    return false;
                }
            }

            return true;
        }

        private static float Length(float x, float y)
        {
            return (float)Math.Sqrt((x * x) + (y * y));
        }
    }
}
