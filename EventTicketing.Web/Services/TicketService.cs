using EventTicketing.Web.Models;
using QRCoder;

namespace EventTicketing.Web.Services
{
    public class TicketService : ITicketService
    {
        private readonly ApplicationDbContext _dbContext;

        public TicketService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<ETicket>> GenerateTicketsForOrder(Order order, Guid eventId, int quantity, decimal ticketPrice)
        {
            var tickets = new List<ETicket>();

            for (int i = 0; i < quantity; i++)
            {
                var ticket = new ETicket
                {
                    OrderID = order.OrderID,
                    EventId = eventId, 
                    PricePaid = ticketPrice,
                    GeneratedDate = DateTime.UtcNow
                };
                tickets.Add(ticket);
            }

            _dbContext.ETickets.AddRange(tickets);

            return tickets;
        }

        public string GenerateQrCodeBase64(string data)
        {
            using var generator = new QRCodeGenerator();
            var qrCodeData = generator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);

            using var qrCode = new PngByteQRCode(qrCodeData);
            byte[] qrCodeAsPngByte = qrCode.GetGraphic(20);

            return $"data:image/png;base64,{Convert.ToBase64String(qrCodeAsPngByte)}";
        }
    }
}
