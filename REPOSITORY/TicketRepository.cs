using BusTicketManagementSystem.MODEL;
using Microsoft.Data.SqlClient;

namespace BusTicketManagementSystem.Repository
{
    public class TicketRepository
    {
        private string connectionString;

        // Ticket ke saath customer ka naam bhi chahiye, isliye JOIN
        private const string SelectTickets =
            "SELECT t.TicketId, t.BusId, t.CustomerId, c.Name, t.SeatNumber, t.Fare " +
            "FROM Tickets t INNER JOIN Customers c ON c.CustomerId = t.CustomerId ";

        public TicketRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public List<Ticket> GetAllTickets()
        {
            return ReadTickets(SelectTickets + "ORDER BY t.TicketId", -1);
        }

        public List<Ticket> GetTicketsByCustomer(int customerId)
        {
            return ReadTickets(SelectTickets + "WHERE t.CustomerId = @customerId ORDER BY t.TicketId", customerId);
        }

        public bool IsSeatBooked(int busId, int seatNumber)
        {
            using SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            using SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Tickets WHERE BusId = @busId AND SeatNumber = @seat", con);
            cmd.Parameters.AddWithValue("@busId", busId);
            cmd.Parameters.AddWithValue("@seat", seatNumber);

            return (int)cmd.ExecuteScalar()! > 0;
        }

        public List<int> GetBookedSeats(int busId)
        {
            List<int> seats = new List<int>();

            using SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            using SqlCommand cmd = new SqlCommand(
                "SELECT SeatNumber FROM Tickets WHERE BusId = @busId ORDER BY SeatNumber", con);
            cmd.Parameters.AddWithValue("@busId", busId);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                seats.Add(reader.GetInt32(0));
            }

            return seats;
        }

        public void AddTicket(Ticket ticket)
        {
            using SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            using SqlCommand cmd = new SqlCommand(
                "INSERT INTO Tickets (BusId, CustomerId, SeatNumber, Fare) " +
                "VALUES (@busId, @customerId, @seat, @fare)", con);
            cmd.Parameters.AddWithValue("@busId", ticket.BusId);
            cmd.Parameters.AddWithValue("@customerId", ticket.CustomerId);
            cmd.Parameters.AddWithValue("@seat", ticket.SeatNumber);
            cmd.Parameters.AddWithValue("@fare", ticket.Fare);
            cmd.ExecuteNonQuery();
        }

        // customerId bhi check hota hai, taake koi dusre ka ticket cancel na kar sake
        public bool DeleteTicket(int ticketId, int customerId)
        {
            using SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            using SqlCommand cmd = new SqlCommand(
                "DELETE FROM Tickets WHERE TicketId = @ticketId AND CustomerId = @customerId", con);
            cmd.Parameters.AddWithValue("@ticketId", ticketId);
            cmd.Parameters.AddWithValue("@customerId", customerId);

            return cmd.ExecuteNonQuery() > 0;
        }

        private List<Ticket> ReadTickets(string sql, int customerId)
        {
            List<Ticket> tickets = new List<Ticket>();

            using SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            using SqlCommand cmd = new SqlCommand(sql, con);
            if (customerId != -1)
            {
                cmd.Parameters.AddWithValue("@customerId", customerId);
            }

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                tickets.Add(new Ticket(
                    reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2),
                    reader.GetString(3), reader.GetInt32(4), reader.GetDecimal(5)));
            }

            return tickets;
        }
    }
}
