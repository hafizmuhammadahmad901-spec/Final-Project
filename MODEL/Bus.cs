namespace BusTicketManagementSystem.MODEL
{
    public class Bus
    {
        public int BusId { get; set; }
        public string BusName { get; set; } = "";
        public string Source { get; set; } = "";
        public string Destination { get; set; } = "";
        public decimal Fare { get; set; }
        public int TotalSeats { get; set; }

        public Bus()
        {
        }

        public Bus(int busId, string busName, string source, string destination, decimal fare, int totalSeats)
        {
            BusId = busId;
            BusName = busName;
            Source = source;
            Destination = destination;
            Fare = fare;
            TotalSeats = totalSeats;
        }

        public Bus(Bus other)
        {
            BusId = other.BusId;
            BusName = other.BusName;
            Source = other.Source;
            Destination = other.Destination;
            Fare = other.Fare;
            TotalSeats = other.TotalSeats;
        }
    }
}
