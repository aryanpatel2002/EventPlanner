using EventPlanner.Api.Entities;

namespace EventPlanner.Api.DTOs.Requests
{
    public class RsvpRequest
    {
        public RsvpStatus Status { get; set; }
        public string Note { get; set; }
    }
}
