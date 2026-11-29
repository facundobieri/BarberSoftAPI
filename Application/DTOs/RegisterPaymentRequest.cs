using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class RegisterPaymentRequest
    {
        [Required]
        [StringLength(30)]
        public string PaymentMethod { get; set; } = string.Empty;
    }
}