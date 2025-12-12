namespace EventPlanner.Api.Entities
{
    public class Guest
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public Event Event { get; set; }

        public string Email { get; set; }
        public string? Name { get; set; }

        public bool IsExternal { get; set; } = true;
    }
}
