using TicketBooker.Enums;

namespace TicketBooker.Models
{
    public class Trip
    {
        public Guid Id { get; private set; }
        public TransportType TransportType { get; set; }
        public Place Origin { get; set; }
        public Place Destination { get; set; }
        public List<Ticket> AvailableTickets { get; set; } = [];

        private Trip() { }

        public Trip(TransportType transportType, Place origin, Place destination)
        {
            Id = Guid.NewGuid();
            TransportType = transportType;
            Origin = origin;
            Destination = destination;
        }
    }
}
