using Microsoft.AspNetCore.Mvc;
using TicketBooker.DTOs.Tickets;
using TicketBooker.Services.Interfaces;

namespace TicketBooker.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        private ITicketsService _ticketsService;

        public TicketsController(ITicketsService ticketsService)
        {
            _ticketsService = ticketsService;
        }

        [HttpPost]
        public async Task CreateTickets(CreateTicketsRequest request, CancellationToken cancellationToken = default)
        {
            await _ticketsService.CreateTicketsAsync(request, cancellationToken);
        }
    }
}
