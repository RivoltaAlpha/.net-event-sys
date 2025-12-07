namespace EventManagement.Models.DTOs.Event
{
    public class EventDto
    {
        public int EventId { get; set; }
        public string EventName { get; set; }
        public DateTime EventDate { get; set; }
        public string EventLocation { get; set; }
        public string EventDescription { get; set; }
        public int UserId { get; set; }
        public string CreatedByUserName { get; set; }
        public DateTime CreatedAt { get; set; }
        public int TotalRegistrations { get; set; }
        public decimal AverageRating { get; set; }
    }
}