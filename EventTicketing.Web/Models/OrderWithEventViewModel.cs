namespace EventTicketing.Web.Models
{
    public class OrderWithEventViewModel
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public Guid EventId { get; set; }
        public string EventName { get; set; }
        public DateTime? EventDate { get; set; }
        public string Venue { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public int AvailableTickets { get; set; }
        public decimal UnitPrice { get; set; }
    }
}