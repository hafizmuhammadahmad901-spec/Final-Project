namespace BusTicketManagementSystem.MODEL
{
    public class Admin
    {
        public int AdminId { get; set; }
        public string Name { get; set; } = "";

        public Admin()
        {
        }

        public Admin(int adminId, string name)
        {
            AdminId = adminId;
            Name = name;
        }

        public Admin(Admin other)
        {
            AdminId = other.AdminId;
            Name = other.Name;
        }
    }
}
