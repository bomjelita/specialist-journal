namespace SpecialistJournal
{
    public class SessionRecord
    {
        public string StudentName { get; set; }
        public string Group { get; set; }
        public string Date { get; set; }
        public string SpecialistType { get; set; }
        public string Topic { get; set; }
        public string Dynamics { get; set; }

        public SessionRecord()
        {
            StudentName = string.Empty;
            Group = string.Empty;
            Date = string.Empty;
            SpecialistType = string.Empty;
            Topic = string.Empty;
            Dynamics = string.Empty;
        }
    }
}