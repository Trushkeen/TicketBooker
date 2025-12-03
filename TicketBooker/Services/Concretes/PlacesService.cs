using TicketBooker.DTOs.Places;
using TicketBooker.Models;
using TicketBooker.Repositories.Interfaces;
using TicketBooker.Services.Interfaces;

namespace TicketBooker.Services.Concretes
{
    public class PlacesService : IPlacesService
    {
        private IPlacesRepository _placesRepository;

        public PlacesService(IPlacesRepository placesRepository)
        {
            _placesRepository = placesRepository;
        }

        public async Task<Guid> GetByNameOrCreateAsync(string name, CancellationToken cancellationToken)
        {
            return await _placesRepository.GetIdByNameOrCreateAsync(name, cancellationToken);
        }

        public async Task UpdateAsync(UpdatePlaceRequest request, CancellationToken cancellationToken)
        {
            await _placesRepository.UpdateAsync(request.Id, request.Name, cancellationToken);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            await _placesRepository.DeleteAsync(id, cancellationToken);
        }
    }
}
