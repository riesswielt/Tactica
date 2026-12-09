using System;
using System.Collections.Generic;
using System.IO;
using Tactica.Core.Storage;
using TaleWorlds.Library;

namespace Tactica
{
    // Usage in the dev console (Ctrl + ~): tactica.export_csv
    public static class ConsoleCommands
    {
        [CommandLineFunctionality.CommandLineArgumentFunction("export_csv", "tactica")]
        public static string ExportCsv(List<string> args)
        {
            var store = SubModule.Store;
            if (store == null)
                return "Tactica is not loaded";

            try
            {
                int count = store.ListBattleFiles().Count;
                if (count == 0)
                    return "No battles recorded yet";

                string path = Path.Combine(store.Folder, "..", "snapshots.csv");
                CsvExporter.ExportFolder(store, path);
                return $"Exported {count} battles to {Path.GetFullPath(path)}";
            }
            catch (Exception e)
            {
                return "Export failed: " + e.Message;
            }
        }
    }
}
