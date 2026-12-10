using System;
using System.IO;
using System.Linq;
using Tactica.Core.Analysis;
using Tactica.Core.Models;
using Tactica.Core.Storage;
using Xunit;

namespace Tactica.Core.Tests
{
    // record -> save -> load -> analyze -> csv, all with a fake battle
    public class PipelineTests : IDisposable
    {
        private readonly string _folder = Path.Combine(Path.GetTempPath(), "tactica_pipeline_" + Guid.NewGuid().ToString("N"));

        public void Dispose()
        {
            if (Directory.Exists(_folder))
                Directory.Delete(_folder, true);
        }

        [Fact]
        public void Fake_battle_goes_through_the_whole_pipeline()
        {
            var store = new BattleStore(_folder);
            var path = store.Save(FakeBattle.Create());
            var record = store.Load(path);

            var summary = BattleAnalyzer.Analyze(record);

            // nobody can die twice
            foreach (var side in new[] { summary.Player, summary.Enemy })
            {
                foreach (var cls in side.ByClass.Values)
                    Assert.True(cls.Lost + cls.Routed <= cls.Fielded);
            }

            // timeline has every loss exactly once
            Assert.Equal(summary.Player.Lost, summary.Timeline.Sum(b => b.PlayerLosses));
            Assert.Equal(summary.Enemy.Lost, summary.Timeline.Sum(b => b.EnemyLosses));

            // kills by one side = losses of the other (minus routed, which have no killer)
            Assert.Equal(summary.Enemy.Lost, summary.Player.Kills);
            Assert.Equal(summary.Player.Lost, summary.Enemy.Kills);

            string csvPath = Path.Combine(_folder, "out.csv");
            CsvExporter.ExportFolder(store, csvPath);
            Assert.Equal(record.Snapshots.Count + 1, File.ReadAllLines(csvPath).Length);
        }

        [Fact]
        public void Same_seed_gives_same_battle()
        {
            string a = BattleStore.Serialize(FakeBattle.Create(seed: 7));
            string b = BattleStore.Serialize(FakeBattle.Create(seed: 7));
            Assert.Equal(a, b);
        }

        [Fact]
        public void Big_battle_file_stays_reasonable()
        {
            // 1000 vs 1000 for 10 minutes, roughly the biggest battle the game allows
            var record = FakeBattle.Create(playerTroops: 1000, enemyTroops: 1000, duration: 600);
            long bytes = BattleStore.Serialize(record).Length;

            Assert.True(bytes < 2_000_000, $"battle file is {bytes / 1024} KB");
        }

        [Fact]
        public void Bundled_sample_still_loads()
        {
            // samples/sample_battle.json is in the repo so people can look at the format
            string sample = Path.Combine(AppContext.BaseDirectory, "sample_battle.json");
            var record = new BattleStore(_folder).Load(sample);

            Assert.Equal(2, record.FormatVersion);
            Assert.NotEmpty(record.Casualties);
            Assert.NotEmpty(BattleAnalyzer.Analyze(record).Timeline);
        }
    }
}
