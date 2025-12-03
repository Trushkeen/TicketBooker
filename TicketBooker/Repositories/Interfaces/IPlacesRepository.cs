using TicketBooker.Models;

namespace TicketBooker.Repositories.Interfaces
{
    public interface IPlacesRepository
    {
        Task<Place> GetByIdAsync(Guid id, CancellationToken cancellationToken);

        Task<Guid> GetIdByNameOrCreateAsync(string name, CancellationToken cancellationToken);

        Task UpdateAsync(Guid id, string name, CancellationToken cancellationToken);

        Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    }
}
