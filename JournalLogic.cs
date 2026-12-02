using System;
using System.Collections.Generic;
using System.Linq;

namespace SpecialistJournal
{
    public static class JournalLogic
    {
        public static void AddRecord(SessionRecord record)
        {
            if (string.IsNullOrWhiteSpace(record.StudentName))
                throw new ArgumentException("ФИО учащегося не может быть пустым");

            var records = DataManager.LoadData();

            // Проверка на дубликаты (ФИО + Дата + Специалист)
            bool isDuplicate = records.Any(r =>
                r.StudentName.Equals(record.StudentName, StringComparison.OrdinalIgnoreCase) &&
                r.Date == record.Date &&
                r.SpecialistType.Equals(record.SpecialistType, StringComparison.OrdinalIgnoreCase));

            if (isDuplicate)
            {
                throw new ArgumentException("Запись о занятии с этим учащимся у данного специалиста на эту дату уже существует!");
            }

            records.Add(record);
            DataManager.SaveData(records);
        }

        public static List<SessionRecord> GetAllRecords() { return DataManager.LoadData(); }

        public static List<SessionRecord> SearchRecords(string query)
        {
            var records = DataManager.LoadData();
            if (string.IsNullOrWhiteSpace(query)) return records; // Оптимизация 4

            query = query.ToLower();
            return records.Where(r =>
                r.StudentName.ToLower().Contains(query) ||
                r.SpecialistType.ToLower().Contains(query) ||
                r.Date.Contains(query)
            ).ToList();
        }

        public static void DeleteRecord(int index)
        {
            var records = DataManager.LoadData();
            if (index >= 0 && index < records.Count)
            {
                records.RemoveAt(index);
                DataManager.SaveData(records);
            }
        }

        public static void UpdateRecord(int index, SessionRecord updated)
        {
            var records = DataManager.LoadData();
            if (index >= 0 && index < records.Count)
            {
                records[index] = updated;
                DataManager.SaveData(records);
            }
        }
    }
}