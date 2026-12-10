using System;
using System.Collections.Generic;
using System.Globalization;
using Tactica.Core.Models;

namespace Tactica.Core.Analysis
{
    // Everything the report window shows, already as text and pixel sizes.
    // Kept here instead of the view model so it can be tested.
    public class BattleReport
    {
        public string Title { get; set; } = "";
        public string Subtitle { get; set; } = "";
        public string TurningPoint { get; set; } = "";
        public List<ClassRow> Classes { get; } = new();
        public List<TimelineBar> Timeline { get; } = new();
        public List<string> Notes { get; } = new();

        public class ClassRow
        {
            public string Name { get; set; } = "";
            public string Player { get; set; } = "";
            public string Enemy { get; set; } = "";
            public string Kills { get; set; } = "";
        }

        public class TimelineBar
        {
            public string Label { get; set; } = "";
            public float PlayerHeight { get; set; }
            public float EnemyHeight { get; set; }
        }

        public static BattleReport Build(BattleRecord record, BattleSummary summary, float maxBarHeight = 120f)
        {
            var report = new BattleReport
            {
                Title = record.Outcome switch
                {
                    BattleOutcome.Victory => "Victory",
                    BattleOutcome.Defeat => "Defeat",
                    _ => "Battle report"
                },
                Subtitle = $"{Time(record.DurationSeconds)}  |  {summary.Player.Fielded} vs {summary.Enemy.Fielded} troops"
            };

            foreach (TroopClass cls in Enum.GetValues(typeof(TroopClass)))
            {
                var mine = summary.Player.Get(cls);
                var theirs = summary.Enemy.Get(cls);
                if (mine.Fielded == 0 && theirs.Fielded == 0)
                    continue;

                report.Classes.Add(new ClassRow
                {
                    Name = cls.ToString(),
                    Player = $"{mine.Lost} / {mine.Fielded}",
                    Enemy = $"{theirs.Lost} / {theirs.Fielded}",
                    Kills = mine.Kills.ToString(CultureInfo.InvariantCulture)
                });
            }

            int max = 1;
            foreach (var b in summary.Timeline)
                max = Math.Max(max, Math.Max(b.PlayerLosses, b.EnemyLosses));

            foreach (var b in summary.Timeline)
            {
                report.Timeline.Add(new TimelineBar
                {
                    Label = Time(b.Start),
                    PlayerHeight = maxBarHeight * b.PlayerLosses / max,
                    EnemyHeight = maxBarHeight * b.EnemyLosses / max
                });
            }

            report.TurningPoint = summary.TurningPoint != null
                ? "Turning point at " + Time(summary.TurningPoint.Value)
                : "No turning point, one side led the whole battle";

            report.Notes.AddRange(summary.Notes);
            if (report.Notes.Count == 0)
                report.Notes.Add("Nothing stood out in this battle.");

            return report;
        }

        // 135 -> "2:15"
        public static string Time(float seconds)
        {
            int s = (int)Math.Max(0, seconds);
            return $"{s / 60}:{s % 60:00}";
        }
    }
}
