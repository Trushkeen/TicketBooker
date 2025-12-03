using Microsoft.AspNetCore.Mvc;
using TicketBooker.DTOs.Trip;
using TicketBooker.DTOs.Trips;
using TicketBooker.Services.Interfaces;

namespace TicketBooker.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class TripsController : ControllerBase
    {
        private ITripsService _tripsService;

        public TripsController(ITripsService tripsService)
        {
            _tripsService = tripsService;
        }

        [HttpGet]
        public async Task<ListAllTripsRequest> ListAll(CancellationToken cancellationToken = default)
        {
            return await _tripsService.ListAllTripsAsync(cancellationToken);
        }

        [HttpPost]
        public async Task<Guid> Create(CreateEmptyTripRequest request, CancellationToken cancellationToken = default)
        {
            return await _tripsService.CreateEmptyTripAsync(request, cancellationToken);
        }
    }
}
