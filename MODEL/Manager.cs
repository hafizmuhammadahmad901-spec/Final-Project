namespace BusTicketManagementSystem.MODEL
{
    public class Manager
    {
        public int ManagerId { get; set; }
        public string Name { get; set; } = "";

        public Manager()
        {
        }

        public Manager(int managerId, string name)
        {
            ManagerId = managerId;
            Name = name;
        }

        public Manager(Manager other)
        {
            ManagerId = other.ManagerId;
            Name = other.Name;
        }
    }
}
