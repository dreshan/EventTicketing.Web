using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventTicketing.Web.Models
{
    public class Order
    {
        [Key]
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public string PaymentStatus { get; set; } = "Pending";
        public string PaymentTransactionID { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public int TicketCount { get; set; }
        public Event? Event { get; internal set; }
        public List<ETicket>? ETickets { get; internal set; } = new List<ETicket>();
    }
}
