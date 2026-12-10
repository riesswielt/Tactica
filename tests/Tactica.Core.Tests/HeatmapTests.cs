using Tactica.Core.Analysis;
using Tactica.Core.Models;
using Xunit;
using static Tactica.Core.Tests.TestData;

namespace Tactica.Core.Tests
{
    public class HeatmapTests
    {
        private static CasualtyEvent At(float x, float y, BattleSide side, CasualtyState state = CasualtyState.Killed)
        {
            var c = Casualty(10, side, TroopClass.Infantry, state: state);
            c.X = x;
            c.Y = y;
            return c;
        }

        [Fact]
        public void Deaths_end_up_in_the_right_corner()
        {
            var recorder = NewRecorder();
            // player dies bottom left, enemy top right
            recorder.AddCasualty(At(0, 0, BattleSide.Attacker));
            recorder.AddCasualty(At(0, 0, BattleSide.Attacker));
            recorder.AddCasualty(At(100, 100, BattleSide.Defender));
            var record = recorder.Finish(BattleOutcome.Victory, 60);

            var map = Heatmap.Build(record, HeatmapKind.Deaths, columns: 10, rows: 10);

            Assert.Equal(1f, map.Player[9, 0]);
            Assert.Equal(0.5f, map.Enemy[0, 9]);
            Assert.Equal(0f, map.Player[0, 9]);
        }

        [Fact]
        public void Routed_troops_are_not_deaths()
        {
            var recorder = NewRecorder();
            recorder.AddCasualty(At(50, 50, BattleSide.Defender, CasualtyState.Routed));
            var map = Heatmap.Build(recorder.Finish(BattleOutcome.Victory, 60), HeatmapKind.Deaths);

            foreach (var v in map.Enemy)
                Assert.Equal(0f, v);
        }

        [Fact]
        public void Presence_is_weighted_by_formation_size()
        {
            var recorder = NewRecorder();
            recorder.AddSnapshot(new FormationSnapshot { Side = BattleSide.Attacker, Units = 40, X = 0, Y = 0 });
            recorder.AddSnapshot(new FormationSnapshot { Side = BattleSide.Defender, Units = 10, X = 200, Y = 0 });
            var map = Heatmap.Build(recorder.Finish(BattleOutcome.Victory, 60), HeatmapKind.Presence, columns: 4, rows: 2);

            // wide area: 4 cells of 50 units, both points on the same row
            Assert.Equal(50f, map.CellSize);
            Assert.Equal(1f, map.Player[0, 0] + map.Player[1, 0]);
            Assert.Equal(0.25f, map.Enemy[0, 3] + map.Enemy[1, 3]);
        }

        [Fact]
        public void Empty_battle_gives_empty_map()
        {
            var map = Heatmap.Build(NewRecorder().Finish(BattleOutcome.Unknown, 0), HeatmapKind.Deaths);
            Assert.Equal(24, map.Columns);
            Assert.Equal(0f, map.Player[0, 0]);
        }

        [Fact]
        public void Fake_battle_has_deaths_near_the_middle()
        {
            var record = FakeBattle.Create();
            var map = Heatmap.Build(record, HeatmapKind.Deaths, columns: 9, rows: 9);

            float middle = map.Player[4, 4] + map.Enemy[4, 4];
            Assert.True(middle > 0, "armies meet in the middle in the fake battle");
        }
    }
}
