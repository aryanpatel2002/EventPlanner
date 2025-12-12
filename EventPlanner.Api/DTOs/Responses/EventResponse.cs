namespace EventPlanner.Api.DTOs.Responses
{
    public class EventResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;

        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }

        public bool IsPublic { get; set; }

        public UserSummary Organizer { get; set; } = new();
        public List<GuestResponse> Guests { get; set; } = new();
        public List<RsvpResponse> Rsvps { get; set; } = new();
        public List<AttachmentResponse> Attachments { get; set; } = new();
    }
}
