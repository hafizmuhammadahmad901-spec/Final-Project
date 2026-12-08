using BusTicketManagementSystem.MODEL;
using Microsoft.Data.SqlClient;

namespace BusTicketManagementSystem.Repository
{
    public class BusRepository
    {
        private string connectionString;

        public BusRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public List<Bus> GetAllBuses()
        {
            List<Bus> buses = new List<Bus>();

            using SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            using SqlCommand cmd = new SqlCommand(
                "SELECT BusId, BusName, Source, Destination, Fare, TotalSeats FROM Buses ORDER BY BusId", con);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                buses.Add(new Bus(
                    reader.GetInt32(0), reader.GetString(1), reader.GetString(2),
                    reader.GetString(3), reader.GetDecimal(4), reader.GetInt32(5)));
            }

            return buses;
        }

        public Bus? GetBusById(int busId)
        {
            foreach (Bus bus in GetAllBuses())
            {
                if (bus.BusId == busId)
                {
                    return bus;
                }
            }

            return null;
        }

        public void AddBus(Bus bus)
        {
            using SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            using SqlCommand cmd = new SqlCommand(
                "INSERT INTO Buses (BusName, Source, Destination, Fare, TotalSeats) " +
                "VALUES (@name, @source, @destination, @fare, @seats)", con);
            cmd.Parameters.AddWithValue("@name", bus.BusName);
            cmd.Parameters.AddWithValue("@source", bus.Source);
            cmd.Parameters.AddWithValue("@destination", bus.Destination);
            cmd.Parameters.AddWithValue("@fare", bus.Fare);
            cmd.Parameters.AddWithValue("@seats", bus.TotalSeats);
            cmd.ExecuteNonQuery();
        }

        public void UpdateFare(int busId, decimal newFare)
        {
            using SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            using SqlCommand cmd = new SqlCommand(
                "UPDATE Buses SET Fare = @fare WHERE BusId = @id", con);
            cmd.Parameters.AddWithValue("@fare", newFare);
            cmd.Parameters.AddWithValue("@id", busId);
            cmd.ExecuteNonQuery();
        }
    }
}
