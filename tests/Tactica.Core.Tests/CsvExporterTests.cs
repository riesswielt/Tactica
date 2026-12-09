using System.Globalization;
using System.IO;
using System.Threading;
using Tactica.Core.Models;
using Tactica.Core.Storage;
using Xunit;

namespace Tactica.Core.Tests
{
    public class CsvExporterTests
    {
        [Fact]
        public void Writes_one_row_per_snapshot()
        {
            var recorder = TestData.NewRecorder();
            recorder.AddSnapshot(new FormationSnapshot { Time = 0, Side = BattleSide.Attacker, Class = TroopClass.Infantry, Units = 40, X = 10.5f, Y = 20.25f, Order = "Stop" });
            recorder.AddSnapshot(new FormationSnapshot { Time = 5, Side = BattleSide.Defender, TeamIndex = 1, FormationIndex = 2, Class = TroopClass.Cavalry, Units = 12, X = -3, Y = 4, Order = "Charge" });
            var record = recorder.Finish(BattleOutcome.Victory, 60);

            var writer = new StringWriter();
            CsvExporter.WriteSnapshots(new[] { record }, writer);
            var lines = writer.ToString().TrimEnd().Split('\n');

            Assert.Equal(3, lines.Length);
            Assert.Equal(CsvExporter.Header, lines[0].TrimEnd('\r'));
            Assert.Equal("20261209_100000,Victory,Attacker,5.0,Defender,1,2,Cavalry,12,-3.00,4.00,Charge", lines[2].TrimEnd('\r'));
        }

        [Fact]
        public void Uses_dot_as_decimal_separator()
        {
            // turkish windows uses comma for decimals, which would break the csv
            var old = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("tr-TR");
            try
            {
                var recorder = TestData.NewRecorder();
                recorder.AddSnapshot(new FormationSnapshot { Time = 2.5f, X = 1.5f, Y = 2.5f, Order = "Stop" });

                var writer = new StringWriter();
                CsvExporter.WriteSnapshots(new[] { recorder.Finish(BattleOutcome.Victory, 10) }, writer);

                Assert.Contains(",2.5,", writer.ToString());
                Assert.Contains(",1.50,2.50,", writer.ToString());
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = old;
            }
        }
    }
}
