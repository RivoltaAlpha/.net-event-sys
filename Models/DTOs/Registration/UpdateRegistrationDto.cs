using System.ComponentModel.DataAnnotations;

namespace EventManagement.Models.DTOs.Registration
{
    public class UpdateRegistrationDto
    {
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Payment amount must be greater than or equal to 0")]
        public decimal PaymentAmount { get; set; }

        public string PaymentStatus { get; set; } = "Pending";
    }
}