using BusTicketManagementSystem.MODEL;
using Microsoft.Data.SqlClient;

namespace BusTicketManagementSystem.Repository
{
    public class CustomerRepository
    {
        private string connectionString;

        public CustomerRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public void AddCustomer(Customer customer)
        {
            using SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            using SqlCommand cmd = new SqlCommand(
                "INSERT INTO Customers (Name, Username, PasswordHash) VALUES (@name, @username, @password)", con);
            cmd.Parameters.AddWithValue("@name", customer.Name);
            cmd.Parameters.AddWithValue("@username", customer.Username);
            cmd.Parameters.AddWithValue("@password", customer.Password);
            cmd.ExecuteNonQuery();
        }

        public Customer? GetCustomerByUsername(string username)
        {
            using SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            using SqlCommand cmd = new SqlCommand(
                "SELECT CustomerId, Name, Username, PasswordHash FROM Customers WHERE Username = @username", con);
            cmd.Parameters.AddWithValue("@username", username);
            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Customer(
                    reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3));
            }

            return null;
        }
    }
}
