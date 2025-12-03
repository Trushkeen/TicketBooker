using TicketBooker.DTOs.Trip;
using TicketBooker.DTOs.Trips;
using TicketBooker.Models;

namespace TicketBooker.Services.Interfaces
{
    public interface ITripsService
    {
        Task<ListAllTripsRequest> ListAllTripsAsync(CancellationToken cancellationToken);

        Task<Guid> CreateEmptyTripAsync(CreateEmptyTripRequest request, CancellationToken cancellationToken);
    }
}
