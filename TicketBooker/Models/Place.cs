namespace TicketBooker.Models
{
    public class Place
    {
        public Guid Id { get; private set; }
        public string Name { get; set; }

        private Place() { }

        public Place(string name)
        {
            Id = Guid.NewGuid();
            Name = name;
        }
    }
}
