namespace EventPlanner.Api.DTOs.Responses
{
    public class GuestResponse
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public bool IsExternal { get; set; }
    }
}
