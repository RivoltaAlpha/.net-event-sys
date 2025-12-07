using System.ComponentModel.DataAnnotations;

namespace EventManagement.Models.DTOs.Feedback
{
    public class CreateFeedbackDto
    {
        [Required]
        public int EventId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [StringLength(2000)]
        public string Comments { get; set; }
    }
}