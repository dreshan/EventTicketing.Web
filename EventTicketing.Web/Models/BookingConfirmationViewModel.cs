namespace EventTicketing.Web.Models
{
    public class BookingConfirmationViewModel
    {
        public Order Order { get; set; } = new Order();
        public string EventTitle { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
