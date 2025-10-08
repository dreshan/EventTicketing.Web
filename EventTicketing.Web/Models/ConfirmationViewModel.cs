namespace EventTicketing.Web.Models
{
    public class ConfirmationViewModel
    {
        public Order Order { get; set; }
        public ETicket Ticket { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public string QRCodeBase64 { get; set; } = string.Empty;
    }
}
