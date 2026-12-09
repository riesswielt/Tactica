using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Tactica.Core.Models;

namespace Tactica.Core.Storage
{
    public class BattleStore
    {
        private static readonly JsonSerializerSettings Settings = new()
        {
            Formatting = Formatting.Indented,
            NullValueHandling = NullValueHandling.Ignore,
            Converters = { new StringEnumConverter() }
        };

        public string Folder { get; }

        public BattleStore(string folder)
        {
            Folder = folder;
        }

        public string Save(BattleRecord record)
        {
            Directory.CreateDirectory(Folder);

            string path = Path.Combine(Folder, $"battle_{record.Id}.json");
            // two battles can't start in the same second normally, but just in case
            int i = 2;
            while (File.Exists(path))
                path = Path.Combine(Folder, $"battle_{record.Id}_{i++}.json");

            File.WriteAllText(path, Serialize(record));
            return path;
        }

        public BattleRecord Load(string path)
        {
            return Deserialize(File.ReadAllText(path));
        }

        // newest first
        public IReadOnlyList<string> ListBattleFiles()
        {
            if (!Directory.Exists(Folder))
                return Array.Empty<string>();

            return Directory.GetFiles(Folder, "battle_*.json")
                .OrderByDescending(f => f, StringComparer.Ordinal)
                .ToList();
        }

        public static string Serialize(BattleRecord record) => JsonConvert.SerializeObject(record, Settings);

        public static BattleRecord Deserialize(string json)
        {
            var record = JsonConvert.DeserializeObject<BattleRecord>(json, Settings);
            if (record == null)
                throw new InvalidDataException("Battle file is empty or invalid");
            return record;
        }
    }
}
