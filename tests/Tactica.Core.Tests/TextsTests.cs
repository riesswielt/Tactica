using System.Linq;
using Tactica.Core.Analysis;
using Tactica.Core.Models;
using Xunit;
using static Tactica.Core.Tests.TestData;

namespace Tactica.Core.Tests
{
    public class TextsTests
    {
        [Fact]
        public void Every_text_has_a_turkish_version()
        {
            var missing = Texts.EnglishKeys.Where(k => !Texts.HasTurkish(k)).ToList();
            Assert.Empty(missing);
        }

        [Theory]
        [InlineData("Türkçe", ReportLanguage.Turkish)]
        [InlineData("Turkish", ReportLanguage.Turkish)]
        [InlineData("English", ReportLanguage.English)]
        [InlineData("Deutsch", ReportLanguage.English)]
        [InlineData(null, ReportLanguage.English)]
        public void Game_language_is_mapped(string? id, ReportLanguage expected)
        {
            Assert.Equal(expected, Texts.FromGameLanguage(id));
        }

        [Fact]
        public void Turkish_percent_goes_first()
        {
            Assert.Equal("%60", Texts.Percent(ReportLanguage.Turkish, 0.6f));
            Assert.Equal("60%", Texts.Percent(ReportLanguage.English, 0.6f));
        }

        [Fact]
        public void Report_in_turkish()
        {
            var recorder = NewRecorder();
            for (int i = 0; i < 6; i++)
                recorder.AddCasualty(Casualty(100 + i, BattleSide.Attacker, TroopClass.Cavalry));
            var record = recorder.Finish(BattleOutcome.Defeat, 200);

            var summary = BattleAnalyzer.Analyze(record, lang: ReportLanguage.Turkish);
            var report = BattleReport.Build(record, summary, lang: ReportLanguage.Turkish);

            Assert.Equal("Yenilgi", report.Title);
            Assert.Contains("Süvari birliklerinde kayıp oranı %60.", summary.Notes);
            Assert.Contains(report.Classes, c => c.Name == "Okçu");
            Assert.NotEmpty(report.Suggestions);
            Assert.Contains("Sonraki savaş için:", report.SummaryText());
        }
    }
}
