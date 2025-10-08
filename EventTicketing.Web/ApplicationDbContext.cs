using EventTicketing.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace EventTicketing.Web
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<User> Users => Set<User>();
        public DbSet<Event> Event { get; set; } = default!;
        public DbSet<TicketType> TicketTypes { get; set; } = default!;
        public DbSet<Order> Orders { get; set; } = default!;
        public DbSet<ETicket> ETickets { get; set; } = default!;
        public DbSet<UserRole> UserRoles { get; set; } = default!;
    }
}
