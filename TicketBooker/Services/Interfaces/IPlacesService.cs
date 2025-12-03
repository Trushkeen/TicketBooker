using TicketBooker.DTOs.Places;
using TicketBooker.Models;

namespace TicketBooker.Services.Interfaces
{
    public interface IPlacesService
    {
        Task<Guid> GetByNameOrCreateAsync(string name, CancellationToken cancellationToken);

        Task UpdateAsync(UpdatePlaceRequest request, CancellationToken cancellationToken);

        Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    }
}
