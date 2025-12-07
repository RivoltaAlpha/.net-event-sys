namespace EventManagement.Models.DTOs.Registration
{
    public class RegistrationDto
    {
        public int RegistrationId { get; set; }
        public int EventId { get; set; }
        public string EventName { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string PaymentStatus { get; set; }
        public decimal PaymentAmount { get; set; }
    }
}