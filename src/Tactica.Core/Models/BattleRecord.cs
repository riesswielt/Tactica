using System;
using System.Collections.Generic;

namespace Tactica.Core.Models
{
    public class BattleRecord
    {
        // bump this if the json layout changes
        // 2: casualties have X/Y (version 1 files load with 0,0)
        public int FormatVersion { get; set; } = 2;

        public string Id { get; set; } = "";
        public DateTime StartedAtUtc { get; set; }
        public string Scene { get; set; } = "";
        public BattleSide PlayerSide { get; set; }
        public BattleOutcome Outcome { get; set; }
        public float DurationSeconds { get; set; }

        // every troop that spawned during the battle, reinforcements included
        public Dictionary<BattleSide, Dictionary<TroopClass, int>> Fielded { get; set; } = new();

        public List<CasualtyEvent> Casualties { get; set; } = new();
        public List<FormationSnapshot> Snapshots { get; set; } = new();

        public BattleSide EnemySide => PlayerSide == BattleSide.Attacker ? BattleSide.Defender : BattleSide.Attacker;

        public int FieldedCount(BattleSide side, TroopClass? cls = null)
        {
            if (!Fielded.TryGetValue(side, out var counts))
                return 0;

            if (cls != null)
                return counts.TryGetValue(cls.Value, out var n) ? n : 0;

            int total = 0;
            foreach (var n in counts.Values)
                total += n;
            return total;
        }
    }
}
