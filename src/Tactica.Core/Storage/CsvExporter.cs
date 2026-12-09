using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Tactica.Core.Models;

namespace Tactica.Core.Storage
{
    /// <summary>
    /// Flattens formation snapshots of many battles into one csv,
    /// easier to load in pandas than a folder of json files.
    /// </summary>
    public static class CsvExporter
    {
        public const string Header = "battle_id,outcome,player_side,time,side,team,formation,class,units,x,y,order";

        public static void WriteSnapshots(IEnumerable<BattleRecord> records, TextWriter writer)
        {
            var inv = CultureInfo.InvariantCulture;
            writer.WriteLine(Header);

            foreach (var r in records)
            {
                foreach (var s in r.Snapshots)
                {
                    writer.WriteLine(string.Join(",",
                        r.Id,
                        r.Outcome,
                        r.PlayerSide,
                        s.Time.ToString("0.0", inv),
                        s.Side,
                        s.TeamIndex.ToString(inv),
                        s.FormationIndex.ToString(inv),
                        s.Class,
                        s.Units.ToString(inv),
                        s.X.ToString("0.00", inv),
                        s.Y.ToString("0.00", inv),
                        s.Order));
                }
            }
        }

        public static void ExportFolder(BattleStore store, string csvPath)
        {
            var records = new List<BattleRecord>();
            foreach (var file in store.ListBattleFiles())
                records.Add(store.Load(file));

            using var writer = new StreamWriter(csvPath);
            WriteSnapshots(records, writer);
        }
    }
}
