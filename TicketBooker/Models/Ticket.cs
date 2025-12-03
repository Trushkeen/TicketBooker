using TicketBooker.Enums;

namespace TicketBooker.Models
{
    public class Ticket
    {
        public Guid Id { get; private set; }
        public TicketType Type { get; set; }
        public Guid TripId { get; set; }
        public Trip Trip { get; set; }

        private Ticket() { }

        public Ticket(TicketType type, Guid tripId)
        {
            Id = Guid.NewGuid();
            Type = type;
            TripId = tripId;
        }
    }
}
