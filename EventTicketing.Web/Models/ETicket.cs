using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventTicketing.Web.Models
{
    public class ETicket
    {
        [Key]
        public int Id { get; set; }
        public int OrderID { get; set; } 
        public Guid EventId { get; set; }
        public string TicketNumber { get; set; } = Guid.NewGuid().ToString().Substring(0, 12); 
        public decimal PricePaid { get; set; }
        public DateTime GeneratedDate { get; set; } = DateTime.UtcNow;
        public bool IsUsed { get; set; } = false;

    }
}
