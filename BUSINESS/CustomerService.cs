using System.Security.Cryptography;
using System.Text;
using BusTicketManagementSystem.MODEL;
using BusTicketManagementSystem.Repository;

namespace BusTicketManagementSystem.BUSINESS
{
    public class CustomerService
    {
        private BusRepository busRepository;
        private TicketRepository ticketRepository;
        private CustomerRepository customerRepository;

        public CustomerService(BusRepository busRepo, TicketRepository ticketRepo, CustomerRepository customerRepo)
        {
            busRepository = busRepo;
            ticketRepository = ticketRepo;
            customerRepository = customerRepo;
        }

        // Password ko plain text ki jagah hash karke save karte hain
        private string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }

        public bool SignUp(string name, string username, string password)
        {
            if (customerRepository.GetCustomerByUsername(username) != null)
            {
                return false;   // username pehle se maujood hai
            }

            customerRepository.AddCustomer(new Customer(0, name, username, HashPassword(password)));
            return true;
        }

        public Customer? Login(string username, string password)
        {
            Customer? customer = customerRepository.GetCustomerByUsername(username);

            if (customer != null && customer.Password == HashPassword(password))
            {
                return customer;
            }

            return null;
        }

        public List<Bus> GetAvailableBuses()
        {
            return busRepository.GetAllBuses();
        }

        public Bus? GetBusById(int busId)
        {
            return busRepository.GetBusById(busId);
        }

        // =============== LAB ASSESSMENT: search by name, category (city) and A-Z ===============
        public List<Bus> SearchBuses(int option, string text)
        {
            List<Bus> result = new List<Bus>();
            List<Bus> allBuses = busRepository.GetAllBuses();

            if (option == 1)
            {
                foreach (Bus bus in allBuses)
                {
                    if (bus.BusName.ToLower().Contains(text.ToLower()))
                    {
                        result.Add(bus);
                    }
                }
            }
            else if (option == 2)
            {
                foreach (Bus bus in allBuses)
                {
                    if (bus.Source.ToLower().Contains(text.ToLower()) ||
                        bus.Destination.ToLower().Contains(text.ToLower()))
                    {
                        result.Add(bus);
                    }
                }
            }
            else if (option == 3)
            {
                result = allBuses;

                // Bubble sort by bus name
                for (int i = 0; i < result.Count - 1; i++)
                {
                    for (int j = 0; j < result.Count - 1 - i; j++)
                    {
                        if (string.Compare(result[j].BusName, result[j + 1].BusName, true) > 0)
                        {
                            Bus temp = result[j];
                            result[j] = result[j + 1];
                            result[j + 1] = temp;
                        }
                    }
                }
            }

            return result;
        }

        public List<int> GetBookedSeats(int busId)
        {
            return ticketRepository.GetBookedSeats(busId);
        }

        public List<Ticket> GetMyTickets(int customerId)
        {
            return ticketRepository.GetTicketsByCustomer(customerId);
        }

        public bool BookTicket(Ticket ticket)
        {
            if (ticketRepository.IsSeatBooked(ticket.BusId, ticket.SeatNumber))
            {
                return false;   // seat pehle se book hai
            }

            ticketRepository.AddTicket(ticket);
            return true;
        }

        public bool CancelTicket(int ticketId, int customerId)
        {
            return ticketRepository.DeleteTicket(ticketId, customerId);
        }
    }
}
