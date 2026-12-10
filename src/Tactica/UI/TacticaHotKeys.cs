using System.Linq;
using TaleWorlds.InputSystem;

namespace Tactica.UI
{
    // Shows up in Options > Key Bindings, so players can change the key.
    // Names come from ModuleData/module_strings.xml
    public class TacticaHotKeys : GameKeyContext
    {
        public const string CategoryId = "TacticaHotKeys";
        public const string OpenReport = "TacticaOpenReport";

        public TacticaHotKeys() : base(CategoryId, 0, GameKeyContextType.AuxiliarySerializedAndShownInOptions)
        {
            RegisterHotKey(new HotKey(OpenReport, CategoryId, InputKey.F9));
        }

        public static void Register()
        {
            if (HotKeyManager.GetAllCategories().Any(c => c.GameKeyCategoryId == CategoryId))
                return;
            HotKeyManager.RegisterContext(new TacticaHotKeys());
        }

        public static GameKeyContext? Category =>
            HotKeyManager.GetAllCategories().FirstOrDefault(c => c.GameKeyCategoryId == CategoryId);

        // e.g. "F9", or whatever the player changed it to
        public static string OpenReportKeyName()
        {
            var hotKey = Category?.GetHotKey(OpenReport);
            if (hotKey == null || hotKey.Keys.Count == 0 || hotKey.Keys[0] == null)
                return "F9";
            return hotKey.Keys[0].InputKey.ToString();
        }
    }
}
