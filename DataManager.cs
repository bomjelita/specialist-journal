using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace SpecialistJournal
{
    public static class DataManager
    {
        // Исправление: путь к файлу относительно папки с exe-файлом
        private static readonly string DataFile = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "journal.json");

        public static List<SessionRecord> LoadData()
        {
            if (!File.Exists(DataFile)) return new List<SessionRecord>();
            try
            {
                string json = File.ReadAllText(DataFile);
                return JsonConvert.DeserializeObject<List<SessionRecord>>(json) ?? new List<SessionRecord>();
            }
            catch { return new List<SessionRecord>(); }
        }

        public static void SaveData(List<SessionRecord> records)
        {
            try
            {
                string json = JsonConvert.SerializeObject(records, Formatting.Indented);
                File.WriteAllText(DataFile, json);
            }
            catch { }
        }
    }
}