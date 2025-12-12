using System.ComponentModel.DataAnnotations;

namespace EventPlanner.Api.DTOs.Requests
{
    public class DeleteEventRequest
    {
        [Required]
        public int EventId { get; set; }
    }
}