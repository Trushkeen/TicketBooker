using TicketBooker.Enums;

namespace TicketBooker.DTOs.Tickets
{
    public class CreateTicketsRequest
    {
        public Guid TripId { get; set; }
        public int Amount { get; set; }
        public TicketType TicketType { get; set; }
    }
}
