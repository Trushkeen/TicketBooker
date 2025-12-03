using TicketBooker.Enums;
using TicketBooker.Models;

namespace TicketBooker.DTOs.Trip
{
    public class CreateEmptyTripRequest
    {
        public string Origin { get; set; }
        public string Destination { get; set; }
        public TransportType TransportType { get; set; }
    }
}
