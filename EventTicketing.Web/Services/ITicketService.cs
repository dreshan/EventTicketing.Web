using EventTicketing.Web.Models;

namespace EventTicketing.Web.Services
{
    public interface ITicketService
    {
        Task<List<ETicket>> GenerateTicketsForOrder(Order order, Guid eventId, int quantity, decimal ticketPrice);
        string GenerateQrCodeBase64(string data);
    }
}
