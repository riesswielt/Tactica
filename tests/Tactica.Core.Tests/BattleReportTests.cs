using System.Linq;
using Tactica.Core.Analysis;
using Tactica.Core.Models;
using Xunit;
using static Tactica.Core.Tests.TestData;

namespace Tactica.Core.Tests
{
    public class BattleReportTests
    {
        [Theory]
        [InlineData(0, "0:00")]
        [InlineData(59.9f, "0:59")]
        [InlineData(135, "2:15")]
        [InlineData(-3, "0:00")]
        public void Time_is_formatted_as_minutes(float seconds, string expected)
        {
            Assert.Equal(expected, BattleReport.Time(seconds));
        }

        [Fact]
        public void Only_classes_that_fought_get_a_row()
        {
            var record = NewRecorder().Finish(BattleOutcome.Victory, 60);
            var report = BattleReport.Build(record, BattleAnalyzer.Analyze(record));

            // test data has no horse archers on either side
            Assert.Equal(new[] { "Infantry", "Ranged", "Cavalry" }, report.Classes.Select(c => c.Name));
            Assert.Equal("Victory", report.Title);
            Assert.Equal("1:00  |  70 vs 60 troops", report.Subtitle);
        }

        [Fact]
        public void Highest_bar_gets_full_height()
        {
            var recorder = NewRecorder();
            recorder.AddCasualty(Casualty(5, BattleSide.Attacker, TroopClass.Infantry));
            for (int i = 0; i < 4; i++)
                recorder.AddCasualty(Casualty(40, BattleSide.Defender, TroopClass.Infantry));
            var record = recorder.Finish(BattleOutcome.Victory, 60);

            var report = BattleReport.Build(record, BattleAnalyzer.Analyze(record), maxBarHeight: 100);

            Assert.Equal(25, report.Timeline[0].PlayerHeight);
            Assert.Equal(100, report.Timeline[1].EnemyHeight);
            Assert.Equal("0:30", report.Timeline[1].Label);
        }

        [Fact]
        public void Long_battle_timeline_is_merged()
        {
            // 10 minutes = 21 buckets of 30s, should become 7 bars of 90s
            var record = FakeBattle.Create(duration: 600);
            var summary = BattleAnalyzer.Analyze(record);
            var report = BattleReport.Build(record, summary, maxBars: 10);

            Assert.Equal(21, summary.Timeline.Count);
            Assert.Equal(7, report.Timeline.Count);
            Assert.Equal("1:30", report.Timeline[1].Label);
            Assert.Contains(report.Timeline, b => b.EnemyHeight == 120 || b.PlayerHeight == 120);
        }

        [Fact]
        public void Summary_text_has_headline_and_first_notes()
        {
            var recorder = NewRecorder();
            for (int i = 0; i < 6; i++)
                recorder.AddCasualty(Casualty(100 + i, BattleSide.Attacker, TroopClass.Cavalry));
            var record = recorder.Finish(BattleOutcome.Defeat, 200);

            var report = BattleReport.Build(record, BattleAnalyzer.Analyze(record));
            report.Notes.Add("extra 1");
            report.Notes.Add("extra 2");
            report.Notes.Add("extra 3");
            string text = report.SummaryText(maxNotes: 2);

            Assert.Contains("You lost 6 of 70, the enemy lost 0 of 60", text);
            Assert.Contains("- You lost 60% of your cavalry.", text);
            Assert.DoesNotContain("extra 2", text);
        }

        [Fact]
        public void Empty_battle_still_has_something_to_say()
        {
            var record = NewRecorder().Finish(BattleOutcome.Unknown, 0);
            var report = BattleReport.Build(record, BattleAnalyzer.Analyze(record));

            Assert.Equal("Battle report", report.Title);
            Assert.Single(report.Notes);
            Assert.All(report.Timeline, b => Assert.Equal(0, b.PlayerHeight));
        }
    }
}
