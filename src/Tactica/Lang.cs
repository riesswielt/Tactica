using Tactica.Core.Analysis;
using TaleWorlds.MountAndBlade;

namespace Tactica
{
    // Picks Turkish or English from the game's language setting.
    internal static class Lang
    {
        public static ReportLanguage Current => Texts.FromGameLanguage(BannerlordConfig.Language);

        public static string T(string key, params object[] args) => Texts.Get(Current, key, args);
    }
}
