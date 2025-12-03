using TicketBooker.DTOs.Tickets;
using TicketBooker.Enums;
using TicketBooker.Repositories.Interfaces;
using TicketBooker.Services.Interfaces;

namespace TicketBooker.Services.Concretes
{
    public class TicketsService : ITicketsService
    {
        private ITicketsRepository _ticketsRepository;
        private ITripsRepository _tripsRepository;

        public TicketsService(ITicketsRepository ticketsRepository, ITripsRepository tripsRepository)
        {
            _ticketsRepository = ticketsRepository;
            _tripsRepository = tripsRepository;
        }

        public async Task CreateTicketsAsync(CreateTicketsRequest request, CancellationToken cancellationToken)
        {
            var trip = await _tripsRepository.GetByIdAsync(request.TripId, cancellationToken);

            if (trip == null)
            {
                throw new ArgumentException("Trip not found", nameof(request.TripId));
            }

            await _ticketsRepository.CreateTicketsAsync(request.TripId, request.TicketType, request.Amount, cancellationToken);
        }
    }
}
