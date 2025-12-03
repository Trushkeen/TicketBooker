using Microsoft.EntityFrameworkCore;
using TicketBooker.Models;
using TicketBooker.Repositories.Interfaces;

namespace TicketBooker.Repositories.Concretes
{
    public class PlacesRepository : IPlacesRepository
    {
        private AppDbContext _context;

        public PlacesRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Place> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Places
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<Guid> GetIdByNameOrCreateAsync(string name, CancellationToken cancellationToken)
        {
            var place = await _context.Places
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Name == name, cancellationToken);

            if (place != null)
            {
                return place.Id;
            }
            else
            {
                var addedPlace = await _context.Places.AddAsync(new Place(name), cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
                return addedPlace.Entity.Id;
            }
        }

        public async Task UpdateAsync(Guid id, string name, CancellationToken cancellationToken)
        {
            await _context.Places
                .Where(x => x.Id == id)
                .ExecuteUpdateAsync(x => x.SetProperty(p => p.Name, name), cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            await _context.Places
                .Where(x => x.Id == id)
                .ExecuteDeleteAsync(cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
