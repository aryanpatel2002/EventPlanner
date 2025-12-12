using System.ComponentModel.DataAnnotations;

namespace EventPlanner.Api.DTOs.Requests
{
    public class CreateAttachmentRequest
    {
        [Required]
        public int EventId { get; set; }
        
        [Required]
        public string FileName { get; set; }
        
        [Required]
        public string ContentType { get; set; }
        
        [Required]
        public long Size { get; set; }
        
        [Required]
        public string Url { get; set; }
    }
}