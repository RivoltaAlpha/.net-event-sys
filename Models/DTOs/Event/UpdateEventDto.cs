using System.ComponentModel.DataAnnotations;

namespace EventManagement.Models.DTOs.Event
{
    public class UpdateEventDto
    {
        [StringLength(200)]
        public string EventName { get; set; }

        public DateTime? EventDate { get; set; }

        [StringLength(500)]
        public string EventLocation { get; set; }

        [StringLength(2000)]
        public string EventDescription { get; set; }
    }
}