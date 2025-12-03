using TicketBooker.DTOs.Tickets;
using TicketBooker.Enums;

namespace TicketBooker.Services.Interfaces
{
    public interface ITicketsService
    {
        Task CreateTicketsAsync(CreateTicketsRequest request, CancellationToken cancellationToken);
    }
}
