using System.Linq;
using Tactica.Core.Analysis;
using Tactica.Core.Models;
using Xunit;
using static Tactica.Core.Tests.TestData;

namespace Tactica.Core.Tests
{
    public class KeyMomentTests
    {
        private const BattleSide Player = BattleSide.Attacker;
        private const BattleSide Enemy = BattleSide.Defender;

        private static BattleReport Build(BattleRecorder recorder, ReportLanguage lang = ReportLanguage.English)
        {
            var record = recorder.Finish(BattleOutcome.Victory, 120);
            return BattleReport.Build(record, BattleAnalyzer.Analyze(record, lang: lang), lang: lang);
        }

        [Fact]
        public void First_blood_worst_and_best_moments()
        {
            var recorder = NewRecorder();
            recorder.AddCasualty(Casualty(12, Enemy, TroopClass.Infantry));
            for (int i = 0; i < 3; i++)
                recorder.AddCasualty(Casualty(40 + i, Player, TroopClass.Infantry));
            for (int i = 0; i < 5; i++)
                recorder.AddCasualty(Casualty(70 + i, Enemy, TroopClass.Infantry));

            var report = Build(recorder);

            Assert.Equal("First blood at 0:12", report.KeyMoments[0]);
            Assert.Contains("Your worst moment: 0:30 to 1:00, 3 troops lost", report.KeyMoments);
            Assert.Contains("Your best moment: 1:00 to 1:30, 5 enemies down", report.KeyMoments);
        }

        [Fact]
        public void Player_and_heroes_are_mentioned()
        {
            var recorder = NewRecorder();
            var me = Casualty(50, Player, TroopClass.Cavalry, state: CasualtyState.Unconscious);
            me.IsHero = true;
            me.IsPlayer = true;
            recorder.AddCasualty(me);
            var lord = Casualty(60, Enemy, TroopClass.Cavalry);
            lord.IsHero = true;
            recorder.AddCasualty(lord);
            recorder.AddCasualty(Casualty(65, Enemy, TroopClass.Infantry, killer: null, state: CasualtyState.Routed));

            var report = Build(recorder, ReportLanguage.Turkish);

            Assert.Contains("Sen 0:50 anında yaralanıp düştün", report.KeyMoments);
            Assert.Contains("Düşen kahramanlar: sende 0, düşmanda 1", report.KeyMoments);
            Assert.Contains("Düşmandan 1 asker kaçtı, senden 0", report.KeyMoments);
        }

        [Fact]
        public void Empty_battle_has_a_placeholder()
        {
            var report = Build(NewRecorder());

            Assert.Equal(new[] { "Nothing happened yet." }, report.KeyMoments);
            Assert.Empty(report.YourHits);
        }

        [Fact]
        public void Matchups_are_sorted_and_split_by_side()
        {
            var recorder = NewRecorder();
            for (int i = 0; i < 4; i++)
                recorder.AddCasualty(Casualty(10 + i, Enemy, TroopClass.Ranged, killer: TroopClass.Cavalry));
            for (int i = 0; i < 2; i++)
                recorder.AddCasualty(Casualty(20 + i, Enemy, TroopClass.Infantry, killer: TroopClass.Ranged));
            recorder.AddCasualty(Casualty(30, Player, TroopClass.Ranged, killer: TroopClass.Infantry));

            var report = Build(recorder);

            Assert.Equal(2, report.YourHits.Count);
            Assert.Equal("Cavalry", report.YourHits[0].Attacker);
            Assert.Equal("Ranged", report.YourHits[0].Target);
            Assert.Equal("4", report.YourHits[0].Count);
            Assert.Single(report.HitsTaken);
            Assert.Equal("Infantry", report.HitsTaken[0].Attacker);
        }
    }
}
