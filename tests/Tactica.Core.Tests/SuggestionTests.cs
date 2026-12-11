using System;
using System.Linq;
using Tactica.Core.Analysis;
using Tactica.Core.Models;
using Xunit;
using static Tactica.Core.Tests.TestData;

namespace Tactica.Core.Tests
{
    public class SuggestionTests
    {
        private const BattleSide Player = BattleSide.Attacker;
        private const BattleSide Enemy = BattleSide.Defender;

        private static BattleRecorder BigArmyRecorder()
        {
            var recorder = new BattleRecorder("battle_terrain_a", Player, new DateTime(2026, 12, 11, 10, 0, 0, DateTimeKind.Utc));
            recorder.AddFielded(Player, TroopClass.Infantry, 100);
            recorder.AddFielded(Enemy, TroopClass.Infantry, 40);
            return recorder;
        }

        [Fact]
        public void Losing_with_more_troops_is_the_first_tip()
        {
            var recorder = BigArmyRecorder();
            for (int i = 0; i < 30; i++)
                recorder.AddCasualty(Casualty(100 + i, Player, TroopClass.Infantry));
            recorder.AddCasualty(Casualty(150, Enemy, TroopClass.Infantry));

            var summary = BattleAnalyzer.Analyze(recorder.Finish(BattleOutcome.Defeat, 300));

            Assert.StartsWith("You had more troops", summary.Suggestions[0]);
        }

        [Fact]
        public void Enemy_archers_are_noticed()
        {
            var recorder = BigArmyRecorder();
            for (int i = 0; i < 12; i++)
                recorder.AddCasualty(Casualty(100 + i, Player, TroopClass.Infantry, killer: TroopClass.Ranged));

            var summary = BattleAnalyzer.Analyze(recorder.Finish(BattleOutcome.Victory, 300));

            Assert.Contains(summary.Suggestions, s => s.StartsWith("Enemy archers"));
        }

        [Fact]
        public void At_most_three_tips()
        {
            // bad at everything: big army lost, early losses, cavalry wiped out
            var recorder = BigArmyRecorder();
            recorder.AddFielded(Player, TroopClass.Cavalry, 20);
            for (int i = 0; i < 60; i++)
                recorder.AddCasualty(Casualty(i, Player, TroopClass.Infantry, killer: TroopClass.Cavalry));
            for (int i = 0; i < 15; i++)
                recorder.AddCasualty(Casualty(i, Player, TroopClass.Cavalry, killer: TroopClass.Infantry));

            var summary = BattleAnalyzer.Analyze(recorder.Finish(BattleOutcome.Defeat, 400));

            Assert.Equal(3, summary.Suggestions.Count);
        }

        [Fact]
        public void Clean_victory_gets_a_positive_tip()
        {
            var recorder = NewRecorder();
            for (int i = 0; i < 20; i++)
                recorder.AddCasualty(Casualty(i * 5, Enemy, TroopClass.Infantry, killer: TroopClass.Ranged));

            var summary = BattleAnalyzer.Analyze(recorder.Finish(BattleOutcome.Victory, 200));

            Assert.Single(summary.Suggestions);
            Assert.StartsWith("No big mistakes", summary.Suggestions[0]);
        }

        [Fact]
        public void Empty_battle_still_has_one_tip()
        {
            var summary = BattleAnalyzer.Analyze(NewRecorder().Finish(BattleOutcome.Unknown, 0));

            Assert.Single(summary.Suggestions);
        }

        [Fact]
        public void Summary_text_lists_the_tips()
        {
            var recorder = BigArmyRecorder();
            for (int i = 0; i < 30; i++)
                recorder.AddCasualty(Casualty(100 + i, Player, TroopClass.Infantry));
            var record = recorder.Finish(BattleOutcome.Defeat, 300);

            var report = BattleReport.Build(record, BattleAnalyzer.Analyze(record));

            Assert.Contains("Next battle:", report.SummaryText());
            Assert.Contains("- You had more troops", report.SummaryText());
        }
    }
}
