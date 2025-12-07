namespace EventManagement.Models.DTOs.Feedback
{
    public class FeedbackDto
    {
        public int FeedbackId { get; set; }
        public int EventId { get; set; }
        public string EventName { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int Rating { get; set; }
        public string Comments { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}