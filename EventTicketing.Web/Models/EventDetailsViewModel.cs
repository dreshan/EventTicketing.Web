using System.ComponentModel.DataAnnotations;

namespace EventTicketing.Web.Models
{
    public class EventDetailsViewModel
    {
        public Event Event { get; set; } = new Event();

        [Required(ErrorMessage = "Please enter the number of tickets.")]
        [Range(1, 10, ErrorMessage = "You can purchase between 1 and 10 tickets.")]
        [Display(Name = "Number of Tickets")]
        public int Quantity { get; set; } = 1;
        public decimal TicketPrice { get; set; } = 25.00m;
        public int CustomerID { get; set;} = 1;
        }
}
