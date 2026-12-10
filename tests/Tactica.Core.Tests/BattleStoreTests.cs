using System;
using System.IO;
using Tactica.Core.Models;
using Tactica.Core.Storage;
using Xunit;

namespace Tactica.Core.Tests
{
    public class BattleStoreTests : IDisposable
    {
        private readonly string _folder = Path.Combine(Path.GetTempPath(), "tactica_tests_" + Guid.NewGuid().ToString("N"));

        public void Dispose()
        {
            if (Directory.Exists(_folder))
                Directory.Delete(_folder, true);
        }

        [Fact]
        public void Save_and_load_gives_same_data()
        {
            var recorder = TestData.NewRecorder();
            recorder.AddCasualty(TestData.Casualty(12.5f, BattleSide.Defender, TroopClass.Infantry, TroopClass.Ranged));
            recorder.AddCasualty(TestData.Casualty(20f, BattleSide.Attacker, TroopClass.Cavalry, null, CasualtyState.Routed));
            recorder.AddSnapshot(new FormationSnapshot { Time = 5, Side = BattleSide.Attacker, Class = TroopClass.Ranged, Units = 20, X = 1.5f, Y = -3f, Order = "Charge" });
            var record = recorder.Finish(BattleOutcome.Victory, 90);

            var store = new BattleStore(_folder);
            string path = store.Save(record);
            var loaded = store.Load(path);

            Assert.Equal(record.Id, loaded.Id);
            Assert.Equal(BattleOutcome.Victory, loaded.Outcome);
            Assert.Equal(20, loaded.FieldedCount(BattleSide.Attacker, TroopClass.Ranged));
            Assert.Equal(2, loaded.Casualties.Count);
            Assert.Equal(TroopClass.Ranged, loaded.Casualties[0].KillerClass);
            Assert.Null(loaded.Casualties[1].KillerClass);
            Assert.Equal("Charge", loaded.Snapshots[0].Order);
        }

        [Fact]
        public void Enums_are_saved_as_text()
        {
            var record = TestData.NewRecorder().Finish(BattleOutcome.Defeat, 10);
            string json = BattleStore.Serialize(record);

            Assert.Contains("\"Defeat\"", json);
            Assert.Contains("\"Attacker\"", json);
        }

        [Fact]
        public void Same_id_does_not_overwrite()
        {
            var store = new BattleStore(_folder);
            var record = TestData.NewRecorder().Finish(BattleOutcome.Victory, 10);

            string first = store.Save(record);
            string second = store.Save(record);

            Assert.NotEqual(first, second);
            Assert.Equal(2, store.ListBattleFiles().Count);
        }

        [Fact]
        public void Version_1_files_still_load()
        {
            // casualties had no position before format version 2
            const string json = "{\"FormatVersion\":1,\"Id\":\"x\",\"PlayerSide\":\"Attacker\",\"Casualties\":[{\"Time\":3.0,\"Side\":\"Defender\",\"Class\":\"Ranged\",\"State\":\"Killed\"}]}";

            var record = BattleStore.Deserialize(json);

            Assert.Equal(1, record.FormatVersion);
            Assert.Equal(0f, record.Casualties[0].X);
            Assert.Equal(TroopClass.Ranged, record.Casualties[0].Class);
        }

        [Fact]
        public void Missing_folder_lists_nothing()
        {
            Assert.Empty(new BattleStore(_folder).ListBattleFiles());
        }
    }
}
