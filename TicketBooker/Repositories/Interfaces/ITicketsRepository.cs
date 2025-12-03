using TicketBooker.Enums;
using TicketBooker.Models;

namespace TicketBooker.Repositories.Interfaces
{
    public interface ITicketsRepository
    {
        Task<Ticket> GetByIdAsync(Guid ticketId, CancellationToken cancellationToken);

        Task CreateTicketsAsync(Guid tripId, TicketType type, int amount, CancellationToken cancellationToken);
    }
}
