namespace CinemaBridge.Domain.Entities
{
    public class SearchAuditEntry
    {
        public int Id { get; set; }

        public string RequestedTitle { get; set; } = string.Empty;

        public string SelectedApi { get; set; } = string.Empty;

        public DateTime RequestedAtUtc { get; set; }

        public int ResultCount { get; set; }

        public bool ServedFromCache { get; set; }
    }
}