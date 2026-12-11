using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Tactica.Core.Models;

namespace Tactica.Core.Analysis
{
    public static class BattleAnalyzer
    {
        // classes smaller than this are ignored for notes, 3 dead out of 4 horsemen isn't really a pattern
        private const int MinGroupSize = 8;
        private const int MaxSuggestions = 3;

        public static BattleSummary Analyze(BattleRecord record, float bucketSeconds = 30f, ReportLanguage lang = ReportLanguage.English)
        {
            var summary = new BattleSummary();
            summary.Player = BuildSideStats(record, record.PlayerSide);
            summary.Enemy = BuildSideStats(record, record.EnemySide);

            summary.BucketSeconds = bucketSeconds;
            BuildTimeline(record, summary, bucketSeconds);
            summary.TurningPoint = FindTurningPoint(record);
            AddNotes(record, summary, lang);
            AddSuggestions(record, summary, lang);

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

        private static void AddNotes(BattleRecord record, BattleSummary summary, ReportLanguage lang)
        {
            var player = summary.Player;

            foreach (var pair in player.ByClass)
            {
                if (pair.Value.Fielded >= MinGroupSize && pair.Value.LossRate >= 0.5f)
                    summary.Notes.Add(Texts.Get(lang, "note.class_loss", Texts.Percent(lang, pair.Value.LossRate), Texts.ClassNameInNote(lang, pair.Key)));
            }

            // a lot of losses right at the start usually means a bad first engagement
            int early = EarlyLosses(record, player, out float earlyLimit);
            if (early > 0)
                summary.Notes.Add(Texts.Get(lang, "note.early", early, player.Lost, earlyLimit.ToString("0", CultureInfo.InvariantCulture)));

            if (WeakArchers(player, out float troopShare, out float killShare))
                summary.Notes.Add(Texts.Get(lang, "note.archers", Texts.Percent(lang, troopShare), Texts.Percent(lang, killShare)));

            if (player.Lost > 0 && summary.Enemy.Lost > 0)
            {
                string ratio = summary.ExchangeRatio.ToString("0.0", CultureInfo.InvariantCulture);
                if (summary.ExchangeRatio >= 2f)
                    summary.Notes.Add(Texts.Get(lang, "note.good_trade", ratio));
                else if (summary.ExchangeRatio < 1f)
                    summary.Notes.Add(Texts.Get(lang, "note.bad_trade", ratio));
            }
        }

        // Advice for the next battle. Most important first, at most MaxSuggestions.
        private static void AddSuggestions(BattleRecord record, BattleSummary summary, ReportLanguage lang)
        {
            var player = summary.Player;
            var enemy = summary.Enemy;
            var tips = new List<string>();
            bool lost = record.Outcome == BattleOutcome.Defeat || summary.ExchangeRatio < 1f;

            if (player.Lost >= MinGroupSize && lost)
            {
                if (player.Fielded >= enemy.Fielded * 1.2f)
                    tips.Add("tip.more_troops_lost");
                else if (enemy.Fielded >= player.Fielded * 1.3f)
                    tips.Add("tip.outnumbered");
            }

            // what killed our troops
            int known = 0, byRanged = 0, byCavalry = 0;
            foreach (var c in record.Casualties)
            {
                if (c.Side != record.PlayerSide || c.State == CasualtyState.Routed || c.KillerClass == null)
                    continue;
                known++;
                if (c.KillerClass == TroopClass.Ranged || c.KillerClass == TroopClass.HorseArcher)
                    byRanged++;
                else if (c.KillerClass == TroopClass.Cavalry)
                    byCavalry++;
            }
            if (known >= MinGroupSize)
            {
                if (byRanged >= known * 0.4f)
                    tips.Add("tip.enemy_ranged");
                if (byCavalry >= known * 0.4f)
                    tips.Add("tip.enemy_cavalry");
            }

            if (EarlyLosses(record, player, out _) > 0)
                tips.Add("tip.early");
            if (WeakArchers(player, out _, out _))
                tips.Add("tip.archers");

            var cavalry = player.Get(TroopClass.Cavalry);
            if (cavalry.Fielded >= MinGroupSize && cavalry.LossRate >= 0.5f)
                tips.Add("tip.cavalry");
            var infantry = player.Get(TroopClass.Infantry);
            if (infantry.Fielded >= MinGroupSize && infantry.LossRate >= 0.5f)
                tips.Add("tip.infantry");

            if (tips.Count == 0)
                tips.Add(record.Outcome == BattleOutcome.Victory && enemy.Lost >= MinGroupSize ? "tip.good" : "tip.none");

            for (int i = 0; i < tips.Count && i < MaxSuggestions; i++)
                summary.Suggestions.Add(Texts.Get(lang, tips[i]));
        }

        // returns 0 when early losses aren't worth mentioning
        private static int EarlyLosses(BattleRecord record, SideStats player, out float earlyLimit)
        {
            earlyLimit = record.DurationSeconds * 0.2f;
            if (player.Lost < 10 || record.DurationSeconds <= 0)
                return 0;

            float limit = earlyLimit;
            int early = record.Casualties.Count(c => c.Side == record.PlayerSide && c.State != CasualtyState.Routed && c.Time <= limit);
            return early >= player.Lost * 0.4f ? early : 0;
        }

        // ranged troops that didn't do much
        private static bool WeakArchers(SideStats player, out float troopShare, out float killShare)
        {
            var ranged = player.Get(TroopClass.Ranged);
            troopShare = (float)ranged.Fielded / Math.Max(1, player.Fielded);
            killShare = player.Kills == 0 ? 0 : (float)ranged.Kills / player.Kills;
            return ranged.Fielded >= MinGroupSize && player.Kills >= 10 && killShare < troopShare / 2;
        }
    }
}
