using BusTicketManagementSystem.MODEL;
using BusTicketManagementSystem.Repository;

namespace BusTicketManagementSystem.BUSINESS
{
    public class ManagerService
    {
        private BusRepository busRepository;
        private TicketRepository ticketRepository;

        public ManagerService(BusRepository busRepo, TicketRepository ticketRepo)
        {
            busRepository = busRepo;
            ticketRepository = ticketRepo;
        }

        public bool Login(string username, string password)
        {
            return username == "manager" && password == "manager1234";
        }

        public List<Bus> GetAllBuses()
        {
            return busRepository.GetAllBuses();
        }

        public Bus? GetBusById(int busId)
        {
            return busRepository.GetBusById(busId);
        }

        public List<Ticket> GetAllTickets()
        {
            return ticketRepository.GetAllTickets();
        }

        public void UpdateBusFare(int busId, decimal newFare)
        {
            busRepository.UpdateFare(busId, newFare);
        }
    }
}

