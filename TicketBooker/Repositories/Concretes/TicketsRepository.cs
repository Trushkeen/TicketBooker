using System.Linq;
using TicketBooker.Enums;
using TicketBooker.Models;
using TicketBooker.Repositories.Interfaces;

namespace TicketBooker.Repositories.Concretes
{
    public class TicketsRepository : ITicketsRepository
    {
        private AppDbContext _context;

        public TicketsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateTicketsAsync(Guid tripId, TicketType type, int amount, CancellationToken cancellationToken)
        {
            await _context.Tickets.AddRangeAsync(Enumerable.Range(0, amount).Select(_ => new Ticket(type, tripId)), cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public Task<Ticket> GetByIdAsync(Guid ticketId, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
