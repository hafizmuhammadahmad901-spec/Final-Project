namespace BusTicketManagementSystem.MODEL
{
    public class Ticket
    {
        public int TicketId { get; set; }
        public int BusId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = "";
        public int SeatNumber { get; set; }
        public decimal Fare { get; set; }

        public Ticket()
        {
        }

        public Ticket(int ticketId, int busId, int customerId, string customerName, int seatNumber, decimal fare)
        {
            TicketId = ticketId;
            BusId = busId;
            CustomerId = customerId;
            CustomerName = customerName;
            SeatNumber = seatNumber;
            Fare = fare;
        }

        public Ticket(Ticket other)
        {
            TicketId = other.TicketId;
            BusId = other.BusId;
            CustomerId = other.CustomerId;
            CustomerName = other.CustomerName;
            SeatNumber = other.SeatNumber;
            Fare = other.Fare;
        }
    }
}
