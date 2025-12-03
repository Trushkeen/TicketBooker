using Microsoft.AspNetCore.Mvc;
using TicketBooker.Services.Interfaces;

namespace TicketBooker.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class PlacesController : ControllerBase
    {
        private IPlacesService _placesService;

        public PlacesController(IPlacesService placesService)
        {
            _placesService = placesService;
        }

        [HttpPost]
        public async Task<Guid> GetByNameOrCreate(string name, CancellationToken cancellationToken = default)
        {
            return await _placesService.GetByNameOrCreateAsync(name, cancellationToken);
        }

        [HttpDelete]
        public async Task DeletePlace(Guid placeId, CancellationToken cancellationToken = default)
        {
            await Task.CompletedTask;
        }
    }
}
