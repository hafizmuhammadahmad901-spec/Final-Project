using BusTicketManagementSystem.MODEL;
using BusTicketManagementSystem.Repository;

namespace BusTicketManagementSystem.BUSINESS
{
    public class AdminService
    {
        private BusRepository busRepository;
        private TicketRepository ticketRepository;

        public AdminService(BusRepository busRepo, TicketRepository ticketRepo)
        {
            busRepository = busRepo;
            ticketRepository = ticketRepo;
        }

        public bool Login(string username, string password)
        {
            return username == "admin" && password == "admin1234";
        }

        public void AddBus(Bus bus)
        {
            busRepository.AddBus(bus);
        }

        public List<Bus> GetAllBuses()
        {
            return busRepository.GetAllBuses();
        }

        public List<Ticket> GetAllTickets()
        {
            return ticketRepository.GetAllTickets();
        }
    }
}
