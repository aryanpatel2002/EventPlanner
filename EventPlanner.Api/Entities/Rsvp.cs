using System;

namespace EventPlanner.Api.Entities
{
    public enum RsvpStatus { Pending = 0, Accepted = 1, Declined = 2 }

    public class Rsvp
    {
        public int Id { get; set; }

        public int EventId { get; set; }
        public Event Event { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public RsvpStatus Status { get; set; } = RsvpStatus.Pending;
        public DateTime RespondedAt { get; set; }
        public string Note { get; set; }
    }
}
