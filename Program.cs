using BusTicketManagementSystem.BUSINESS;
using BusTicketManagementSystem.Repository;

namespace BusTicketManagementSystem
{
    internal static class Program
    {
        
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            
            string connectionString =
                @"Server=AHMAD\SQLEXPRESS;Database=BusTicketDB;Trusted_Connection=True;TrustServerCertificate=True;";

            BusRepository busRepository = new BusRepository(connectionString);
            TicketRepository ticketRepository = new TicketRepository(connectionString);
            CustomerRepository customerRepository = new CustomerRepository(connectionString);

            AdminService adminService = new AdminService(busRepository, ticketRepository);
            ManagerService managerService = new ManagerService(busRepository, ticketRepository);
            CustomerService customerService = new CustomerService(busRepository, ticketRepository, customerRepository);

            Application.Run(new WelcomeForm(adminService, managerService, customerService));
        }
    }
}
