namespace EventPlanner.Api.DTOs.Requests
{
    public class UpdateAttachmentRequest
    {
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public long? Size { get; set; }
        public string Url { get; set; }
    }
}