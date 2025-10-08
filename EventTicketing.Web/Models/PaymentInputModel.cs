using System.ComponentModel.DataAnnotations;

namespace EventTicketing.Web.Models
{
    public class PaymentInputModel
    {
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Card number is required.")]
        [CreditCard(ErrorMessage = "Invalid credit card number.")]
        [Display(Name = "Card Number")]
        public string CardNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Name on card is required.")]
        [Display(Name = "Name on Card")]
        public string CardHolderName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Expiry date is required.")]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/\d{2}$", ErrorMessage = "Format must be MM/YY.")]
        [Display(Name = "Expiry Date (MM/YY)")]
        public string ExpiryDate { get; set; } = string.Empty;

        [Required(ErrorMessage = "CVC is required.")]
        [StringLength(4, MinimumLength = 3, ErrorMessage = "CVC must be 3 or 4 digits.")]
        public string CVC { get; set; } = string.Empty;

        [Required]
        public Guid EventId { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        [Required]
        public decimal TicketPrice { get; set; }
    }
}
