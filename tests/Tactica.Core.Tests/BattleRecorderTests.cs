using Tactica.Core.Models;
using Xunit;

namespace Tactica.Core.Tests
{
    public class BattleRecorderTests
    {
        [Fact]
        public void Fielded_counts_add_up()
        {
            var recorder = TestData.NewRecorder();
            recorder.AddFielded(BattleSide.Attacker, TroopClass.Infantry, 5);

            var record = recorder.Finish(BattleOutcome.Victory, 100);

            Assert.Equal(45, record.FieldedCount(BattleSide.Attacker, TroopClass.Infantry));
            Assert.Equal(75, record.FieldedCount(BattleSide.Attacker));
            Assert.Equal(0, record.FieldedCount(BattleSide.Defender, TroopClass.Cavalry));
        }

        [Fact]
        public void Snapshot_only_after_interval()
        {
            var recorder = TestData.NewRecorder();

            Assert.True(recorder.ShouldSnapshot(0f));
            Assert.False(recorder.ShouldSnapshot(2f));
            Assert.False(recorder.ShouldSnapshot(4.9f));
            Assert.True(recorder.ShouldSnapshot(5.1f));
            Assert.False(recorder.ShouldSnapshot(9f));
        }

        [Fact]
        public void Nothing_is_added_after_finish()
        {
            var recorder = TestData.NewRecorder();
            recorder.AddCasualty(TestData.Casualty(1, BattleSide.Defender, TroopClass.Infantry));
            var record = recorder.Finish(BattleOutcome.Victory, 10);

            recorder.AddCasualty(TestData.Casualty(11, BattleSide.Defender, TroopClass.Infantry));

            Assert.Single(record.Casualties);
            Assert.False(recorder.ShouldSnapshot(20));
        }
    }
}
