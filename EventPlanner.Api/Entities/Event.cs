using System;
using System.Collections.Generic;

namespace EventPlanner.Api.Entities
{
    public class Event
    {
        public int Id { get; set; } // Auto-increment

        public string Title { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }

        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }

        public bool IsPublic { get; set; } = true;

        public int OrganizerId { get; set; }
        public User Organizer { get; set; }

        public string? GoogleCalendarEventId { get; set; }

        public ICollection<Rsvp> Rsvps { get; set; } = new List<Rsvp>();
        public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
        public ICollection<Guest> Guests { get; set; } = new List<Guest>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
