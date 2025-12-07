using System.ComponentModel.DataAnnotations;

namespace EventManagement.Models.DTOs.Event
{
    public class CreateEventDto
    {
        [Required(ErrorMessage = "Event name is required")]
        [StringLength(200, ErrorMessage = "Event name cannot exceed 200 characters")]
        public string EventName { get; set; }

        [Required(ErrorMessage = "Event date is required")]
        public DateTime EventDate { get; set; }

        [Required(ErrorMessage = "Event location is required")]
        [StringLength(500)]
        public string EventLocation { get; set; }

        [StringLength(2000)]
        public string EventDescription { get; set; }

        [Required]
        public int UserId { get; set; }
    }
}