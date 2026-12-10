using System.Globalization;
using Tactica.Core.Analysis;
using Tactica.Core.Models;
using Xunit;
using static Tactica.Core.Tests.TestData;

namespace Tactica.Core.Tests
{
    public class BattleAnalyzerTests
    {
        private const BattleSide Player = BattleSide.Attacker;
        private const BattleSide Enemy = BattleSide.Defender;

        [Fact]
        public void Counts_losses_and_kills_per_class()
        {
            var recorder = NewRecorder();
            recorder.AddCasualty(Casualty(10, Enemy, TroopClass.Infantry, TroopClass.Ranged));
            recorder.AddCasualty(Casualty(11, Enemy, TroopClass.Infantry, TroopClass.Ranged));
            recorder.AddCasualty(Casualty(12, Enemy, TroopClass.Infantry, TroopClass.Cavalry, CasualtyState.Unconscious));
            recorder.AddCasualty(Casualty(13, Player, TroopClass.Infantry, TroopClass.Infantry));
            recorder.AddCasualty(Casualty(14, Enemy, TroopClass.Infantry, null, CasualtyState.Routed));

            var summary = BattleAnalyzer.Analyze(recorder.Finish(BattleOutcome.Victory, 60));

            Assert.Equal(1, summary.Player.Lost);
            Assert.Equal(2, summary.Player.Get(TroopClass.Ranged).Kills);
            Assert.Equal(1, summary.Player.Get(TroopClass.Cavalry).Kills);
            Assert.Equal(3, summary.Enemy.Lost);
            Assert.Equal(1, summary.Enemy.Routed);
            Assert.Equal(3f, summary.ExchangeRatio);
        }

        [Fact]
        public void Timeline_puts_losses_in_right_bucket()
        {
            var recorder = NewRecorder();
            recorder.AddCasualty(Casualty(5, Player, TroopClass.Infantry));
            recorder.AddCasualty(Casualty(35, Enemy, TroopClass.Infantry));
            recorder.AddCasualty(Casualty(40, Enemy, TroopClass.Infantry));

            var summary = BattleAnalyzer.Analyze(recorder.Finish(BattleOutcome.Victory, 70), bucketSeconds: 30);

            Assert.Equal(3, summary.Timeline.Count);
            Assert.Equal(1, summary.Timeline[0].PlayerLosses);
            Assert.Equal(2, summary.Timeline[1].EnemyLosses);
            Assert.Equal(0, summary.Timeline[2].EnemyLosses);
        }

        [Fact]
        public void Turning_point_is_found_when_lead_changes()
        {
            var recorder = NewRecorder();
            // player loses 5 early, then enemy loses 15 later
            for (int i = 0; i < 5; i++)
                recorder.AddCasualty(Casualty(10 + i, Player, TroopClass.Infantry));
            for (int i = 0; i < 15; i++)
                recorder.AddCasualty(Casualty(50 + i, Enemy, TroopClass.Infantry));

            var summary = BattleAnalyzer.Analyze(recorder.Finish(BattleOutcome.Victory, 100));

            // 70 vs 60 troops: enemy loss rate passes 5/70 at the 5th enemy death (5/60)
            Assert.Equal(54f, summary.TurningPoint);
        }

        [Fact]
        public void No_turning_point_when_one_side_leads()
        {
            var recorder = NewRecorder();
            recorder.AddCasualty(Casualty(10, Enemy, TroopClass.Infantry));
            recorder.AddCasualty(Casualty(20, Enemy, TroopClass.Infantry));

            var summary = BattleAnalyzer.Analyze(recorder.Finish(BattleOutcome.Victory, 30));

            Assert.Null(summary.TurningPoint);
        }

        [Fact]
        public void Notes_mention_heavy_cavalry_losses()
        {
            var recorder = NewRecorder();
            for (int i = 0; i < 6; i++)
                recorder.AddCasualty(Casualty(100 + i, Player, TroopClass.Cavalry));

            var summary = BattleAnalyzer.Analyze(recorder.Finish(BattleOutcome.Defeat, 200));

            Assert.Contains(summary.Notes, n => n.Contains("cavalry"));
        }

        [Fact]
        public void Notes_mention_useless_archers()
        {
            var recorder = NewRecorder();
            for (int i = 0; i < 20; i++)
                recorder.AddCasualty(Casualty(i * 5, Enemy, TroopClass.Infantry, i == 0 ? TroopClass.Ranged : TroopClass.Infantry));

            var summary = BattleAnalyzer.Analyze(recorder.Finish(BattleOutcome.Victory, 120));

            Assert.Contains(summary.Notes, n => n.StartsWith("Archers"));
        }

        [Fact]
        public void Notes_look_the_same_on_turkish_windows()
        {
            var old = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
            try
            {
                var recorder = NewRecorder();
                for (int i = 0; i < 6; i++)
                    recorder.AddCasualty(Casualty(100 + i, Player, TroopClass.Cavalry));

                var summary = BattleAnalyzer.Analyze(recorder.Finish(BattleOutcome.Defeat, 200));

                Assert.Contains("You lost 60% of your cavalry.", summary.Notes);
            }
            finally
            {
                CultureInfo.CurrentCulture = old;
            }
        }

        [Fact]
        public void Empty_battle_does_not_crash()
        {
            var summary = BattleAnalyzer.Analyze(NewRecorder().Finish(BattleOutcome.Unknown, 0));

            Assert.Single(summary.Timeline);
            Assert.DoesNotContain(summary.Notes, n => n.Contains("trade"));
        }
    }
}
