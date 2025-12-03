using Microsoft.EntityFrameworkCore;
using TicketBooker.Enums;
using TicketBooker.Models;
using TicketBooker.Repositories.Interfaces;

namespace TicketBooker.Repositories.Concretes
{
    public class TripsRepository : ITripsRepository
    {
        private readonly AppDbContext _context;

        public TripsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Trip>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Trips
                .AsNoTracking()
                .Include(x => x.Origin)
                .Include(x => x.Destination)
                .Include(x => x.AvailableTickets)
                .ToListAsync(cancellationToken);
        }

        public async Task<Guid> CreateEmptyTripAsync(
            TransportType transportType,
            Place origin,
            Place destination,
            CancellationToken cancellationToken = default
        )
        {
            var newTrip = await _context.Trips.AddAsync(new Trip(transportType, origin, destination), cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return newTrip.Entity.Id;
        }

        public async Task<Trip> GetByIdAsync(Guid tripId, CancellationToken cancellationToken = default)
        {
            return await _context.Trips
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == tripId, cancellationToken);
        }
    }
}
