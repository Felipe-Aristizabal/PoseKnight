using System;
using PoseKnight.Application.Recognition;
using UnityEngine;

namespace PoseKnight.Infrastructure.Storage
{
    /// <summary>Reads the file that experiment 9 of the study puts next to the network.</summary>
    public static class CalibrationFile
    {
        public static Calibration Read(string json)
        {
            Sheet sheet = JsonUtility.FromJson<Sheet>(json);
            var trigger = new TriggerSettings(
                sheet.trigger.enter, sheet.trigger.exit, sheet.trigger.confirm, sheet.trigger.rearm);
            var rules = new RuleThresholds
            {
                SwingSpeed = sheet.rules.swingSpeed,
                SwingLength = sheet.rules.swingLength,
                SwingRise = sheet.rules.swingRise,
                GuardHeight = sheet.rules.guardHeight,
                GuardWidth = sheet.rules.guardWidth,
                GuardForearm = sheet.rules.guardForearm,
                GuardTravel = sheet.rules.guardTravel,
                BowReach = sheet.rules.bowReach,
                BowHeight = sheet.rules.bowHeight,
                ChinDistance = sheet.rules.chinDistance
            };
            return new Calibration(trigger, rules);
        }

        // The names are those in the file.
        [Serializable]
        private sealed class Sheet
        {
            public TriggerRow trigger;
            public RulesRow rules;
        }

        [Serializable]
        private sealed class TriggerRow
        {
            public float enter;
            public float exit;
            public int confirm;
            public float rearm;
        }

        [Serializable]
        private sealed class RulesRow
        {
            public float swingSpeed;
            public float swingLength;
            public float swingRise;
            public float guardHeight;
            public float guardWidth;
            public float guardForearm;
            public float guardTravel;
            public float bowReach;
            public float bowHeight;
            public float chinDistance;
        }
    }
}
