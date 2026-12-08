namespace BusTicketManagementSystem.MODEL
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";  

        public Customer()
        {
        }

        public Customer(int customerId, string name, string username, string password)
        {
            CustomerId = customerId;
            Name = name;
            Username = username;
            Password = password;
        }

        public Customer(Customer other)
        {
            CustomerId = other.CustomerId;
            Name = other.Name;
            Username = other.Username;
            Password = other.Password;
        }
    }
}
