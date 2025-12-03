namespace TicketBooker.DTOs.Trips
{
    public class GetTripRequest
    {
        public string OriginName { get; set; }
        public string DestinationName { get; set; }
        public int TicketsCount { get; set; }
    }
}
