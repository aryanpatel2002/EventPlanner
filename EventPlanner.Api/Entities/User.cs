using System;
using System.Collections.Generic;

namespace EventPlanner.Api.Entities
{
    public enum UserRole { Employee = 0, Organizer = 1, Admin = 2 }

    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public UserRole Role { get; set; } = UserRole.Employee;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public ICollection<Event> OrganizedEvents { get; set; }
        public ICollection<Rsvp> Rsvps { get; set; }

        public string? GoogleRefreshToken { get; set; }
        public string? GoogleAccessToken { get; set; }
        public DateTime? GoogleAccessTokenExpiry { get; set; }
    }
}
