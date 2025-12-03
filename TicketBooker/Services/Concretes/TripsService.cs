using TicketBooker.DTOs.Trip;
using TicketBooker.DTOs.Trips;
using TicketBooker.Models;
using TicketBooker.Repositories.Interfaces;
using TicketBooker.Services.Interfaces;

namespace TicketBooker.Services.Concretes
{
    public class TripsService : ITripsService
    {
        private ITripsRepository _tripsRepository;
        private IPlacesRepository _placesRepository;

        public TripsService(ITripsRepository tripsRepository, IPlacesRepository placesRepository)
        {
            _tripsRepository = tripsRepository;
            _placesRepository = placesRepository;
        }

        public async Task<ListAllTripsRequest> ListAllTripsAsync(CancellationToken cancellationToken)
        {
            var trips = await _tripsRepository.GetAllAsync(cancellationToken);
            var tripsView = trips.Select(x => new GetTripRequest
            {
                OriginName = x.Origin.Name,
                DestinationName = x.Destination.Name,
                TicketsCount = x.AvailableTickets.Count
            });

            return new ListAllTripsRequest
            {
                Trips = tripsView.ToList()
            };
        }

        public async Task<Guid> CreateEmptyTripAsync(CreateEmptyTripRequest request, CancellationToken cancellationToken = default)
        {
            var originPlaceId = await _placesRepository.GetIdByNameOrCreateAsync(request.Origin, cancellationToken);
            var destPlaceId = await _placesRepository.GetIdByNameOrCreateAsync(request.Destination, cancellationToken);

            var originPlace = await _placesRepository.GetByIdAsync(originPlaceId, cancellationToken);
            var destPlace = await _placesRepository.GetByIdAsync(destPlaceId, cancellationToken);

            return await
                _tripsRepository.CreateEmptyTripAsync(request.TransportType, originPlace, destPlace, cancellationToken);
        }
    }
}
