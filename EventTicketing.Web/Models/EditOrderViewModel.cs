namespace EventTicketing.Web.Models
{
    public class EditOrderViewModel
    {
        public int OrderId { get; set; }
        public string EventName { get; set; }
        public int OldQuantity { get; set; }
        public int NewQuantity { get; set; }
        public decimal PricePerTicket { get; set; }
    }
}
