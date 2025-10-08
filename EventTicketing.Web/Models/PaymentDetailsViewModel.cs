namespace EventTicketing.Web.Models
{
    public class PaymentDetailsViewModel
    {
        public Order Order { get; set; } = new Order();
        public decimal TotalAmount { get; set;} = 0.00m;
        public int OrderId { get; set; }
        public string CardNumber { get; set; } = string.Empty;  
        public string CardHolderName { get; set; } = string.Empty;
        public string ExpiryMonth { get; set; } = string.Empty;
        public string ExpiryYear { get; set; } = string.Empty;
        public string CVV { get; set; } = string.Empty;
        public bool SaveCard { get; set; } = false;
        public string CardType { get; set; }

    }
}
