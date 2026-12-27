namespace PoseKnight.Domain.Runs
{
    /// <summary>Rewards hitting without a miss.</summary>
    public sealed class Combo
    {
        /// <summary>The streak with the highest multiplier.</summary>
        public const int Longest = 20;

        public int Streak { get; private set; }

        public int Best { get; private set; }

        public int Multiplier
        {
            get
            {
                if (Streak >= Longest)
                {
                    return 4;
                }

                if (Streak >= 10)
                {
                    return 3;
                }

                return Streak >= 5 ? 2 : 1;
            }
        }

        public void RegisterHit()
        {
            Streak++;
            if (Streak > Best)
            {
                Best = Streak;
            }
        }

        public void RegisterMiss()
        {
            Streak = 0;
        }
    }
}
