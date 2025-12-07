using System.ComponentModel.DataAnnotations;

namespace EventManagement.Models.DTOs.Payment
{
    public class CreatePaymentDto
    {
        [Required]
        public int RegistrationId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        [Required]
        public string PaymentMethod { get; set; }

        public string PaymentStatus { get; set; } = "Completed";
    }
}