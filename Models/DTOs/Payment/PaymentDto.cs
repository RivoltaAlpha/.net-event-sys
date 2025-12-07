namespace EventManagement.Models.DTOs.Payment
{
    public class PaymentDto
    {
        public int PaymentId { get; set; }
        public int RegistrationId { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentStatus { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
    }
}