using EventPlanner.Api.Entities;

namespace EventPlanner.Api.DTOs.Responses
{
    public class RsvpResponse
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public UserSummary User { get; set; }

        public RsvpStatus Status { get; set; }
        public string Note { get; set; }
        public DateTime RespondedAt { get; set; }
    }
}
