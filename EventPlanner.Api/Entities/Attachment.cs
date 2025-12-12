namespace EventPlanner.Api.Entities
{
    public class Attachment
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public Event Event { get; set; }

        public string FileName { get; set; }
        public string ContentType { get; set; }
        public long Size { get; set; }
        public string Url { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
