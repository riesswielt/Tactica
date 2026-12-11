using System.Collections.Generic;
using Tactica.Core.Models;

namespace Tactica.Core.Analysis
{
    public class ClassStats
    {
        public int Fielded { get; set; }
        public int Lost { get; set; }     // killed + knocked out
        public int Routed { get; set; }
        public int Kills { get; set; }

        public float LossRate => Fielded == 0 ? 0 : (float)Lost / Fielded;
    }

    public class SideStats
    {
        public BattleSide Side { get; set; }
        public Dictionary<TroopClass, ClassStats> ByClass { get; } = new();

        public int Fielded => Sum(c => c.Fielded);
        public int Lost => Sum(c => c.Lost);
        public int Routed => Sum(c => c.Routed);
        public int Kills => Sum(c => c.Kills);

        public ClassStats Get(TroopClass cls)
        {
            if (!ByClass.TryGetValue(cls, out var stats))
            {
                stats = new ClassStats();
                ByClass[cls] = stats;
            }
            return stats;
        }

        private int Sum(System.Func<ClassStats, int> f)
        {
            int total = 0;
            foreach (var c in ByClass.Values)
                total += f(c);
            return total;
        }
    }

    public class TimelineBucket
    {
        public float Start { get; set; }
        public int PlayerLosses { get; set; }
        public int EnemyLosses { get; set; }
    }

    public class BattleSummary
    {
        public SideStats Player { get; set; } = new();
        public SideStats Enemy { get; set; } = new();
        public List<TimelineBucket> Timeline { get; } = new();
        public float BucketSeconds { get; set; } = 30f;

        // last moment the side with fewer losses changed, null if one side led the whole time
        public float? TurningPoint { get; set; }

        public List<string> Notes { get; } = new();

        // what to do differently next time
        public List<string> Suggestions { get; } = new();

        // enemy losses per own loss
        public float ExchangeRatio => Player.Lost == 0 ? Enemy.Lost : (float)Enemy.Lost / Player.Lost;
    }
}
