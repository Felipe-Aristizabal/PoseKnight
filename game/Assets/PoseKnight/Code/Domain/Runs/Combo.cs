namespace PoseKnight.Domain.Runs
{
    /// <summary>Rewards hitting without a miss.</summary>
    public sealed class Combo
    {
        public int Streak { get; private set; }

        public int Best { get; private set; }

        public int Multiplier
        {
            get
            {
                if (Streak >= 20)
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
