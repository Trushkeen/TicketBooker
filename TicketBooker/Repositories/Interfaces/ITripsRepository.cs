using TicketBooker.Enums;
using TicketBooker.Models;

namespace TicketBooker.Repositories.Interfaces
{
    public interface ITripsRepository
    {
        Task<List<Trip>> GetAllAsync(CancellationToken cancellationToken);

        Task<Trip> GetByIdAsync(Guid tripId, CancellationToken cancellationToken);

        Task<Guid> CreateEmptyTripAsync(TransportType transportType, Place origin, Place destination, CancellationToken cancellationToken);
    }
}
