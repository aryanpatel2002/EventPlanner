namespace EventPlanner.Api.DTOs.Requests
{
    public class CreateEventRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }

        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }

        public bool IsPublic { get; set; }

        public List<string> GuestEmails { get; set; } = new();
    }
}
