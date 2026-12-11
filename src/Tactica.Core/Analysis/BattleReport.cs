using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Tactica.Core.Models;

namespace Tactica.Core.Analysis
{
    // Everything the report window shows, already as text and pixel sizes.
    // Kept here instead of the view model so it can be tested.
    public class BattleReport
    {
        public string Title { get; set; } = "";
        public string Subtitle { get; set; } = "";
        public string Headline { get; set; } = "";
        public string TurningPoint { get; set; } = "";
        public List<ClassRow> Classes { get; } = new();
        public List<TimelineBar> Timeline { get; } = new();
        public List<string> Notes { get; } = new();
        public List<string> Suggestions { get; } = new();
        public List<string> KeyMoments { get; } = new();
        public List<Matchup> YourHits { get; } = new();
        public List<Matchup> HitsTaken { get; } = new();
        public ReportLanguage Language { get; set; }

        public class ClassRow
        {
            public string Name { get; set; } = "";
            public string Player { get; set; } = "";
            public string Enemy { get; set; } = "";
            public string Kills { get; set; } = "";
        }

        // "your cavalry took down 95 of their archers"
        public class Matchup
        {
            public string Attacker { get; set; } = "";
            public string Target { get; set; } = "";
            public string Count { get; set; } = "";
        }

        public class TimelineBar
        {
            public string Label { get; set; } = "";
            public float PlayerHeight { get; set; }
            public float EnemyHeight { get; set; }
        }

        public static BattleReport Build(BattleRecord record, BattleSummary summary, float maxBarHeight = 120f, int maxBars = 10,
            ReportLanguage lang = ReportLanguage.English)
        {
            var report = new BattleReport
            {
                Language = lang,
                Title = Texts.Get(lang, record.Outcome switch
                {
                    BattleOutcome.Victory => "title.victory",
                    BattleOutcome.Defeat => "title.defeat",
                    _ => "title.report"
                }),
                Subtitle = Texts.Get(lang, "subtitle", Time(record.DurationSeconds), summary.Player.Fielded, summary.Enemy.Fielded),
                Headline = Texts.Get(lang, "headline", summary.Player.Lost, summary.Player.Fielded, summary.Enemy.Lost, summary.Enemy.Fielded)
            };

            foreach (TroopClass cls in Enum.GetValues(typeof(TroopClass)))
            {
                var mine = summary.Player.Get(cls);
                var theirs = summary.Enemy.Get(cls);
                if (mine.Fielded == 0 && theirs.Fielded == 0)
                    continue;

                report.Classes.Add(new ClassRow
                {
                    Name = Texts.ClassName(lang, cls),
                    Player = $"{mine.Lost} / {mine.Fielded}",
                    Enemy = $"{theirs.Lost} / {theirs.Fielded}",
                    Kills = mine.Kills.ToString(CultureInfo.InvariantCulture)
                });
            }

            // long battles have too many 30s buckets for the window, so merge neighbours
            var buckets = Merge(summary.Timeline, maxBars);

            int max = 1;
            foreach (var b in buckets)
                max = Math.Max(max, Math.Max(b.PlayerLosses, b.EnemyLosses));

            foreach (var b in buckets)
            {
                report.Timeline.Add(new TimelineBar
                {
                    Label = Time(b.Start),
                    PlayerHeight = maxBarHeight * b.PlayerLosses / max,
                    EnemyHeight = maxBarHeight * b.EnemyLosses / max
                });
            }

            report.TurningPoint = summary.TurningPoint != null
                ? Texts.Get(lang, "turning.at", Time(summary.TurningPoint.Value))
                : Texts.Get(lang, "turning.none");

            report.Notes.AddRange(summary.Notes);
            if (report.Notes.Count == 0)
                report.Notes.Add(Texts.Get(lang, "note.none"));
            report.Suggestions.AddRange(summary.Suggestions);

            AddKeyMoments(report, record, summary);
            AddMatchups(report.YourHits, record, record.EnemySide, lang);
            AddMatchups(report.HitsTaken, record, record.PlayerSide, lang);

            return report;
        }

        // plain text version for the game's popup, used when the window couldn't be shown
        public string SummaryText(int maxNotes = 3)
        {
            var lines = new List<string> { Subtitle, "", Headline, TurningPoint, "" };
            for (int i = 0; i < Notes.Count && i < maxNotes; i++)
                lines.Add("- " + Notes[i]);
            if (Suggestions.Count > 0)
            {
                lines.Add("");
                lines.Add(Texts.Get(Language, "ui.next_battle") + ":");
                foreach (var tip in Suggestions)
                    lines.Add("- " + tip);
            }
            return string.Join("\n", lines).TrimEnd();
        }

        private static void AddKeyMoments(BattleReport report, BattleRecord record, BattleSummary summary)
        {
            float bucketSeconds = summary.BucketSeconds;
            var lang = report.Language;
            var moments = report.KeyMoments;

            var fallen = record.Casualties.Where(c => c.State != CasualtyState.Routed).OrderBy(c => c.Time).ToList();
            if (fallen.Count > 0)
                moments.Add(Texts.Get(lang, "moment.first", Time(fallen[0].Time)));

            var worst = summary.Timeline.OrderByDescending(b => b.PlayerLosses).FirstOrDefault();
            if (worst != null && worst.PlayerLosses > 0)
                moments.Add(Texts.Get(lang, "moment.worst", Time(worst.Start), Time(worst.Start + bucketSeconds), worst.PlayerLosses));

            var best = summary.Timeline.OrderByDescending(b => b.EnemyLosses).FirstOrDefault();
            if (best != null && best.EnemyLosses > 0)
                moments.Add(Texts.Get(lang, "moment.best", Time(best.Start), Time(best.Start + bucketSeconds), best.EnemyLosses));

            var player = fallen.FirstOrDefault(c => c.IsPlayer);
            if (player != null)
                moments.Add(Texts.Get(lang, "moment.player_down", Time(player.Time)));

            int ourHeroes = fallen.Count(c => c.IsHero && !c.IsPlayer && c.Side == record.PlayerSide);
            int theirHeroes = fallen.Count(c => c.IsHero && c.Side == record.EnemySide);
            if (ourHeroes + theirHeroes > 0)
                moments.Add(Texts.Get(lang, "moment.heroes", ourHeroes, theirHeroes));

            if (summary.Player.Routed + summary.Enemy.Routed > 0)
                moments.Add(Texts.Get(lang, "moment.routed", summary.Enemy.Routed, summary.Player.Routed));

            if (moments.Count == 0)
                moments.Add(Texts.Get(lang, "moment.none"));
        }

        // top 3 killer class -> victim class pairs for casualties on the given side
        private static void AddMatchups(List<Matchup> list, BattleRecord record, BattleSide victims, ReportLanguage lang, int max = 3)
        {
            var top = record.Casualties
                .Where(c => c.Side == victims && c.State != CasualtyState.Routed && c.KillerClass != null)
                .GroupBy(c => (killer: c.KillerClass!.Value, victim: c.Class))
                .OrderByDescending(g => g.Count())
                .Take(max);

            foreach (var g in top)
            {
                list.Add(new Matchup
                {
                    Attacker = Texts.ClassName(lang, g.Key.killer),
                    Target = Texts.ClassName(lang, g.Key.victim),
                    Count = g.Count().ToString(CultureInfo.InvariantCulture)
                });
            }
        }

        private static List<TimelineBucket> Merge(List<TimelineBucket> timeline, int maxBars)
        {
            if (timeline.Count <= maxBars)
                return timeline;

            int size = (timeline.Count + maxBars - 1) / maxBars;
            var merged = new List<TimelineBucket>();
            for (int i = 0; i < timeline.Count; i += size)
            {
                var bucket = new TimelineBucket { Start = timeline[i].Start };
                for (int j = i; j < Math.Min(i + size, timeline.Count); j++)
                {
                    bucket.PlayerLosses += timeline[j].PlayerLosses;
                    bucket.EnemyLosses += timeline[j].EnemyLosses;
                }
                merged.Add(bucket);
            }
            return merged;
        }

        // 135 -> "2:15"
        public static string Time(float seconds)
        {
            int s = (int)Math.Max(0, seconds);
            return $"{s / 60}:{s % 60:00}";
        }
    }
}
