using System;
using System.Collections.Generic;
using System.Globalization;
using Tactica.Core.Models;

namespace Tactica.Core.Analysis
{
    public enum ReportLanguage
    {
        English,
        Turkish
    }

    // All text the mod shows, in English and Turkish.
    // Missing Turkish lines fall back to English.
    public static class Texts
    {
        private static readonly Dictionary<string, string> En = new()
        {
            ["title.victory"] = "Victory",
            ["title.defeat"] = "Defeat",
            ["title.report"] = "Battle report",
            ["subtitle"] = "{0}  |  {1} vs {2} troops",
            ["headline"] = "You lost {0} of {1}, the enemy lost {2} of {3}",
            ["turning.at"] = "Turning point at {0}",
            ["turning.none"] = "No turning point, one side led the whole battle",

            ["note.none"] = "Nothing stood out in this battle.",
            ["note.class_loss"] = "You lost {0} of your {1}.",
            ["note.early"] = "{0} of your {1} losses happened in the first {2} seconds.",
            ["note.archers"] = "Archers were {0} of your army but got only {1} of the kills.",
            ["note.good_trade"] = "Good trade: {0} enemies down for each of your troops.",
            ["note.bad_trade"] = "Bad trade: only {0} enemies down for each of your troops.",

            ["tip.more_troops_lost"] = "You had more troops and still lost. Keep your formations together and attack at the same time, not one by one.",
            ["tip.outnumbered"] = "You were outnumbered. Defend on high ground and let the enemy come to you.",
            ["tip.enemy_ranged"] = "Enemy archers caused most of your losses. Close the distance fast in shield wall, or send cavalry at their archers.",
            ["tip.enemy_cavalry"] = "Enemy cavalry caused most of your losses. Keep your infantry close to your archers and form a square or shield wall against charges.",
            ["tip.early"] = "Many losses came early. Let your archers shoot first and send the infantry in after the enemy is worn down.",
            ["tip.archers"] = "Your archers did little. Put them behind your infantry on higher ground with a clear line of fire.",
            ["tip.cavalry"] = "Your cavalry took heavy losses. Hit the enemy flanks or archers instead of charging spears head on.",
            ["tip.infantry"] = "Your infantry was worn down. Keep it in shield wall and attack only after your archers and cavalry have done their job.",
            ["tip.good"] = "No big mistakes. Try the same plan against a stronger army.",
            ["tip.none"] = "Not enough happened for advice. A bigger battle gives better suggestions.",

            ["class.Infantry"] = "Infantry",
            ["class.Ranged"] = "Ranged",
            ["class.Cavalry"] = "Cavalry",
            ["class.HorseArcher"] = "Horse archers",
            // as used inside the "class_loss" note
            ["class_note.Infantry"] = "infantry",
            ["class_note.Ranged"] = "archers",
            ["class_note.Cavalry"] = "cavalry",
            ["class_note.HorseArcher"] = "horse archers",

            ["moment.first"] = "First blood at {0}",
            ["moment.worst"] = "Your worst moment: {0} to {1}, {2} troops lost",
            ["moment.best"] = "Your best moment: {0} to {1}, {2} enemies down",
            ["moment.routed"] = "{0} enemies fled, {1} of your troops fled",
            ["moment.player_down"] = "You were knocked out at {0}",
            ["moment.heroes"] = "Heroes down: {0} on your side, {1} on theirs",
            ["moment.none"] = "Nothing happened yet.",

            ["ui.troops"] = "Troops",
            ["ui.class"] = "Class",
            ["ui.you_lost"] = "You lost",
            ["ui.enemy_lost"] = "Enemy lost",
            ["ui.your_kills"] = "Your kills",
            ["ui.losses"] = "Losses over time",
            ["ui.you"] = "You",
            ["ui.enemy"] = "Enemy",
            ["ui.notes"] = "Notes",
            ["ui.next_battle"] = "Next battle",
            ["ui.key_moments"] = "Key moments",
            ["ui.matchups"] = "Who beat whom",
            ["ui.your_hits"] = "Your troops",
            ["ui.hits_taken"] = "Enemy troops",
            ["ui.attacker"] = "Attacker",
            ["ui.target"] = "Target",
            ["ui.down"] = "Down",
            ["ui.heat_deaths"] = "Heatmap: where troops fell",
            ["ui.heat_moves"] = "Heatmap: where formations moved",
            ["ui.show_deaths"] = "Show deaths",
            ["ui.show_moves"] = "Show movement",
            ["ui.heat_legend"] = "Gold: you, grey: enemy. Seen from above.",
            ["ui.close"] = "Close",
            ["ui.details"] = "Detailed report",
            ["ui.key_details"] = "{0}: show / hide this report",
            ["ui.key_summary"] = "Press {0} any time in battle for the detailed report",

            ["msg.recording"] = "Tactica: recording this battle, press {0} for the report",
            ["msg.saved"] = "Tactica: battle saved. You lost {0}/{1}, enemy lost {2}/{3}",
            ["msg.save_failed"] = "Tactica: could not save the battle, see rgl_log for details."
        };

        private static readonly Dictionary<string, string> Tr = new()
        {
            ["title.victory"] = "Zafer",
            ["title.defeat"] = "Yenilgi",
            ["title.report"] = "Savaş raporu",
            ["subtitle"] = "{0}  |  Sen {1}, düşman {2} asker",
            ["headline"] = "Kaybın: {0}/{1}, düşmanın kaybı: {2}/{3}",
            ["turning.at"] = "Dönüm noktası: {0}",
            ["turning.none"] = "Dönüm noktası yok, savaş boyunca hep aynı taraf öndeydi",

            ["note.none"] = "Bu savaşta göze çarpan bir şey olmadı.",
            ["note.class_loss"] = "{1} birliklerinde kayıp oranı {0}.",
            ["note.early"] = "{1} kaybının {0} tanesi ilk {2} saniyede oldu.",
            ["note.archers"] = "Okçular ordunun {0} kadarıydı ama düşmanların sadece {1} kadarını onlar düşürdü.",
            ["note.good_trade"] = "İyi takas: kaybettiğin her askere karşı {0} düşman düştü.",
            ["note.bad_trade"] = "Kötü takas: kaybettiğin her askere karşı sadece {0} düşman düştü.",

            ["tip.more_troops_lost"] = "Sayıca üstündün ama yine de kaybettin. Birliklerini bir arada tut ve tek tek değil, aynı anda saldır.",
            ["tip.outnumbered"] = "Sayıca azdın. Yüksek bir yerde savun ve düşmanın sana gelmesini bekle.",
            ["tip.enemy_ranged"] = "Kayıplarının çoğunu düşman okçuları verdirdi. Kalkan duvarıyla hızla yaklaş ya da süvarini onların okçularına gönder.",
            ["tip.enemy_cavalry"] = "Kayıplarının çoğunu düşman süvarisi verdirdi. Piyadeni okçularına yakın tut, hücumlara karşı kare ya da kalkan duvarı düzenine geç.",
            ["tip.early"] = "Kayıpların savaşın başında yoğunlaştı. Önce okçuların ateş etsin, piyadeni düşman yıprandıktan sonra gönder.",
            ["tip.archers"] = "Okçuların az iş çıkardı. Onları piyadenin arkasında, görüşü açık ve yüksek bir yere yerleştir.",
            ["tip.cavalry"] = "Süvarin ağır kayıp verdi. Mızraklılara önden dalmak yerine düşmanın yanlarına ya da okçularına saldır.",
            ["tip.infantry"] = "Piyaden eridi. Onu kalkan duvarında tut, okçuların ve süvarin işini yaptıktan sonra saldırt.",
            ["tip.good"] = "Büyük bir hata yok. Aynı planı daha güçlü bir orduya karşı dene.",
            ["tip.none"] = "Öneri için yeterince şey olmadı. Daha büyük bir savaş daha iyi öneriler verir.",

            ["class.Infantry"] = "Piyade",
            ["class.Ranged"] = "Okçu",
            ["class.Cavalry"] = "Süvari",
            ["class.HorseArcher"] = "Atlı okçu",
            ["class_note.Infantry"] = "Piyade",
            ["class_note.Ranged"] = "Okçu",
            ["class_note.Cavalry"] = "Süvari",
            ["class_note.HorseArcher"] = "Atlı okçu",

            ["moment.first"] = "İlk kan: {0}",
            ["moment.worst"] = "En zor anın: {0} - {1} arası, {2} kayıp",
            ["moment.best"] = "En iyi anın: {0} - {1} arası, {2} düşman düştü",
            ["moment.routed"] = "Düşmandan {0} asker kaçtı, senden {1}",
            ["moment.player_down"] = "Sen {0} anında yaralanıp düştün",
            ["moment.heroes"] = "Düşen kahramanlar: sende {0}, düşmanda {1}",
            ["moment.none"] = "Henüz bir şey olmadı.",

            ["ui.troops"] = "Birlikler",
            ["ui.class"] = "Sınıf",
            ["ui.you_lost"] = "Kaybın",
            ["ui.enemy_lost"] = "Düşman kaybı",
            ["ui.your_kills"] = "Öldürdüğün",
            ["ui.losses"] = "Zamana göre kayıplar",
            ["ui.you"] = "Sen",
            ["ui.enemy"] = "Düşman",
            ["ui.notes"] = "Notlar",
            ["ui.next_battle"] = "Sonraki savaş için",
            ["ui.key_moments"] = "Kilit anlar",
            ["ui.matchups"] = "Kim kimi yendi",
            ["ui.your_hits"] = "Senin birliklerin",
            ["ui.hits_taken"] = "Düşman birlikleri",
            ["ui.attacker"] = "Vuran",
            ["ui.target"] = "Hedef",
            ["ui.down"] = "Düşen",
            ["ui.heat_deaths"] = "Isı haritası: askerlerin düştüğü yerler",
            ["ui.heat_moves"] = "Isı haritası: birliklerin dolaştığı yerler",
            ["ui.show_deaths"] = "Ölümleri göster",
            ["ui.show_moves"] = "Hareketi göster",
            ["ui.heat_legend"] = "Sarı: sen, gri: düşman. Yukarıdan görünüm.",
            ["ui.close"] = "Kapat",
            ["ui.details"] = "Detaylı rapor",
            ["ui.key_details"] = "{0}: raporu aç / kapat",
            ["ui.key_summary"] = "Detaylı rapor için savaşta istediğin an {0} tuşuna bas",

            ["msg.recording"] = "Tactica: bu savaş kaydediliyor, rapor için {0} tuşuna bas",
            ["msg.saved"] = "Tactica: savaş kaydedildi. Kaybın {0}/{1}, düşmanın kaybı {2}/{3}",
            ["msg.save_failed"] = "Tactica: savaş kaydedilemedi, ayrıntılar rgl_log dosyasında."
        };

        public static IEnumerable<string> EnglishKeys => En.Keys;
        public static bool HasTurkish(string key) => Tr.ContainsKey(key);

        public static string Get(ReportLanguage lang, string key, params object[] args)
        {
            var table = lang == ReportLanguage.Turkish ? Tr : En;
            if (!table.TryGetValue(key, out var text) && !En.TryGetValue(key, out text))
                text = key;
            return args.Length == 0 ? text : string.Format(CultureInfo.InvariantCulture, text, args);
        }

        public static string ClassName(ReportLanguage lang, TroopClass cls) => Get(lang, "class." + cls);
        public static string ClassNameInNote(ReportLanguage lang, TroopClass cls) => Get(lang, "class_note." + cls);

        // 0.6 -> "60%" or "%60". Not using P0 because it depends on the pc's culture.
        public static string Percent(ReportLanguage lang, float value)
        {
            string number = Math.Round(value * 100).ToString(CultureInfo.InvariantCulture);
            return lang == ReportLanguage.Turkish ? "%" + number : number + "%";
        }

        // the game's language id, e.g. "English" or "Türkçe"
        public static ReportLanguage FromGameLanguage(string? id)
        {
            if (string.IsNullOrEmpty(id))
                return ReportLanguage.English;
            return id!.StartsWith("Türk", StringComparison.OrdinalIgnoreCase)
                   || id.StartsWith("Turk", StringComparison.OrdinalIgnoreCase)
                   || id.Equals("TR", StringComparison.OrdinalIgnoreCase)
                ? ReportLanguage.Turkish
                : ReportLanguage.English;
        }
    }
}
