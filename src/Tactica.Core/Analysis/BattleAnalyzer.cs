using System;
using System.Globalization;
using System.Linq;
using Tactica.Core.Models;

namespace Tactica.Core.Analysis
{
    public static class BattleAnalyzer
    {
        // classes smaller than this are ignored for notes, 3 dead out of 4 horsemen isn't really a pattern
        private const int MinGroupSize = 8;

        public static BattleSummary Analyze(BattleRecord record, float bucketSeconds = 30f)
        {
            var summary = new BattleSummary();
            summary.Player = BuildSideStats(record, record.PlayerSide);
            summary.Enemy = BuildSideStats(record, record.EnemySide);

            BuildTimeline(record, summary, bucketSeconds);
            summary.TurningPoint = FindTurningPoint(record);
            AddNotes(record, summary);

            return summary;
        }

        private static SideStats BuildSideStats(BattleRecord record, BattleSide side)
        {
            var stats = new SideStats { Side = side };

            if (record.Fielded.TryGetValue(side, out var fielded))
            {
                foreach (var pair in fielded)
                    stats.Get(pair.Key).Fielded = pair.Value;
            }

            foreach (var c in record.Casualties)
            {
                if (c.Side == side)
                {
                    if (c.State == CasualtyState.Routed)
                        stats.Get(c.Class).Routed++;
                    else
                        stats.Get(c.Class).Lost++;
                }
                else if (c.KillerClass != null && c.State != CasualtyState.Routed)
                {
                    stats.Get(c.KillerClass.Value).Kills++;
                }
            }

            return stats;
        }

        private static void BuildTimeline(BattleRecord record, BattleSummary summary, float bucketSeconds)
        {
            float end = Math.Max(record.DurationSeconds, record.Casualties.Count > 0 ? record.Casualties.Max(c => c.Time) : 0);
            int count = (int)(end / bucketSeconds) + 1;

            for (int i = 0; i < count; i++)
                summary.Timeline.Add(new TimelineBucket { Start = i * bucketSeconds });

            foreach (var c in record.Casualties)
            {
                if (c.State == CasualtyState.Routed)
                    continue;

                var bucket = summary.Timeline[(int)(Math.Max(0, c.Time) / bucketSeconds)];
                if (c.Side == record.PlayerSide)
                    bucket.PlayerLosses++;
                else
                    bucket.EnemyLosses++;
            }
        }

        private static float? FindTurningPoint(BattleRecord record)
        {
            // compare loss *rates* instead of raw numbers, otherwise the bigger army always looks like it's losing
            float playerSize = Math.Max(1, record.FieldedCount(record.PlayerSide));
            float enemySize = Math.Max(1, record.FieldedCount(record.EnemySide));

            int playerLost = 0, enemyLost = 0;
            int lastSign = 0;
            float? turningPoint = null;

            foreach (var c in record.Casualties.OrderBy(c => c.Time))
            {
                if (c.State == CasualtyState.Routed)
                    continue;

                if (c.Side == record.PlayerSide)
                    playerLost++;
                else
                    enemyLost++;

                int sign = Math.Sign(enemyLost / enemySize - playerLost / playerSize);
                if (sign == 0)
                    continue;

                if (lastSign != 0 && sign != lastSign)
                    turningPoint = c.Time;
                lastSign = sign;
            }

            return turningPoint;
        }

        private static void AddNotes(BattleRecord record, BattleSummary summary)
        {
            var player = summary.Player;

            foreach (var pair in player.ByClass)
            {
                if (pair.Value.Fielded >= MinGroupSize && pair.Value.LossRate >= 0.5f)
                    summary.Notes.Add($"You lost {Percent(pair.Value.LossRate)} of your {Name(pair.Key)}.");
            }

            // a lot of losses right at the start usually means a bad first engagement
            if (player.Lost >= 10 && record.DurationSeconds > 0)
            {
                float earlyLimit = record.DurationSeconds * 0.2f;
                int early = record.Casualties.Count(c => c.Side == record.PlayerSide && c.State != CasualtyState.Routed && c.Time <= earlyLimit);
                if (early >= player.Lost * 0.4f)
                    summary.Notes.Add($"{early} of your {player.Lost} losses happened in the first {earlyLimit.ToString("0", CultureInfo.InvariantCulture)} seconds.");
            }

            // ranged troops that didn't do much
            var ranged = player.Get(TroopClass.Ranged);
            if (ranged.Fielded >= MinGroupSize && player.Kills >= 10)
            {
                float troopShare = (float)ranged.Fielded / Math.Max(1, player.Fielded);
                float killShare = (float)ranged.Kills / player.Kills;
                if (killShare < troopShare / 2)
                    summary.Notes.Add($"Archers were {Percent(troopShare)} of your army but got only {Percent(killShare)} of the kills.");
            }

            if (player.Lost > 0 && summary.Enemy.Lost > 0)
            {
                if (summary.ExchangeRatio >= 2f)
                    summary.Notes.Add($"Good trade: {summary.ExchangeRatio.ToString("0.0", CultureInfo.InvariantCulture)} enemies down for each of your troops.");
                else if (summary.ExchangeRatio < 1f)
                    summary.Notes.Add($"Bad trade: only {summary.ExchangeRatio.ToString("0.0", CultureInfo.InvariantCulture)} enemies down for each of your troops.");
            }
        }

        // P0 depends on the pc's culture ("80 %", "%80"...), so format it by hand
        private static string Percent(float value) => Math.Round(value * 100).ToString(CultureInfo.InvariantCulture) + "%";

        private static string Name(TroopClass cls) => cls switch
        {
            TroopClass.Infantry => "infantry",
            TroopClass.Ranged => "archers",
            TroopClass.Cavalry => "cavalry",
            TroopClass.HorseArcher => "horse archers",
            _ => cls.ToString()
        };
    }
}
