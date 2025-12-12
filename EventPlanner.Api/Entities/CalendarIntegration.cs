using System;

namespace EventPlanner.Api.Entities
{
    public class CalendarIntegration
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public string GoogleUserId { get; set; }
        public string RefreshToken { get; set; }
        public string AccessToken { get; set; }
        public DateTime? AccessTokenExpiry { get; set; }
        public string CalendarId { get; set; }
    }
}
