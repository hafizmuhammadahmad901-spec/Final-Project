using BusTicketManagementSystem.BUSINESS;
using BusTicketManagementSystem.MODEL;

namespace BusTicketManagementSystem.UI
{
    // Sirf input aur output yahan hota hai. Rules aur database ka kaam services/repositories karti hain.
    public class ConsoleUI
    {
        private AdminService adminService;
        private ManagerService managerService;
        private CustomerService customerService;

        public ConsoleUI(AdminService adminService, ManagerService managerService, CustomerService customerService)
        {
            this.adminService = adminService;
            this.managerService = managerService;
            this.customerService = customerService;
        }

        // ================= MAIN MENU =================
        public void Run()
        {
            Console.WriteLine("Bus Ticket Management System");

            int choice;
            do
            {
                Console.WriteLine("\n===== MAIN MENU =====");
                Console.WriteLine("1. Admin");
                Console.WriteLine("2. Manager");
                Console.WriteLine("3. Customer");
                Console.WriteLine("4. Exit");
                choice = ReadInt("Enter your choice: ");

                if (choice == 1)
                {
                    string username = ReadText("Enter Admin Username: ");
                    string password = ReadText("Enter Admin Password: ");

                    if (adminService.Login(username, password))
                    {
                        Console.WriteLine("Admin Login Successful!");
                        AdminMenu();
                    }
                    else
                    {
                        Console.WriteLine("Invalid username or password!");
                    }
                }
                else if (choice == 2)
                {
                    string username = ReadText("Enter Manager Username: ");
                    string password = ReadText("Enter Manager Password: ");

                    if (managerService.Login(username, password))
                    {
                        Console.WriteLine("Manager Login Successful!");
                        ManagerMenu();
                    }
                    else
                    {
                        Console.WriteLine("Invalid username or password!");
                    }
                }
                else if (choice == 3)
                {
                    CustomerMenu();
                }
                else if (choice == 4)
                {
                    Console.WriteLine("Thank you for using the system!");
                }
                else
                {
                    Console.WriteLine("Invalid choice!");
                }

            } while (choice != 4);
        }

        // ================= ADMIN =================
        private void AdminMenu()
        {
            int choice;
            do
            {
                Console.WriteLine("\n===== ADMIN MENU =====");
                Console.WriteLine("1. View All Buses");
                Console.WriteLine("2. Add New Bus");
                Console.WriteLine("3. View All Tickets");
                Console.WriteLine("4. View Buses Page by Page");
                Console.WriteLine("5. Back to Main Menu");
                choice = ReadInt("Enter your choice: ");

                if (choice == 1)
                {
                    ShowBuses(adminService.GetAllBuses());
                }
                else if (choice == 2)
                {
                    string name = ReadText("Enter Bus Name: ");
                    string source = ReadText("Enter Source: ");
                    string destination = ReadText("Enter Destination: ");
                    decimal fare = ReadDecimal("Enter Fare: ");
                    int seats = ReadInt("Enter Total Seats: ");

                    if (fare <= 0 || seats <= 0)
                    {
                        Console.WriteLine("Fare and seats must be greater than zero!");
                    }
                    else if (source.ToLower() == destination.ToLower())
                    {
                        Console.WriteLine("Source and destination cannot be the same!");
                    }
                    else
                    {
                        adminService.AddBus(new Bus(0, name, source, destination, fare, seats));
                        Console.WriteLine("Bus added successfully!");
                    }
                }
                else if (choice == 3)
                {
                    ShowTickets(adminService.GetAllTickets(), true);
                }
                else if (choice == 4)
                {
                    ShowBusesPageByPage(adminService.GetAllBuses());
                }
                else if (choice != 5)
                {
                    Console.WriteLine("Invalid choice!");
                }

            } while (choice != 5);
        }

        private void ShowBusesPageByPage(List<Bus> buses)
        {
            int pageSize = 5;
            int totalPages = (buses.Count + pageSize - 1) / pageSize;
            int page = 1;

            if (buses.Count == 0)
            {
                Console.WriteLine("No buses available.");
                return;
            }

            string input;
            do
            {
                Console.WriteLine("\n--- Page " + page + " of " + totalPages + " ---");
                ShowBuses(buses.Skip((page - 1) * pageSize).Take(pageSize).ToList());

                input = ReadText("[N] Next  [P] Previous  [Q] Quit: ").ToLower();

                if (input == "n" && page < totalPages)
                {
                    page++;
                }
                else if (input == "p" && page > 1)
                {
                    page--;
                }

            } while (input != "q");
        }

        // ================= MANAGER =================
        private void ManagerMenu()
        {
            int choice;
            do
            {
                Console.WriteLine("\n===== MANAGER MENU =====");
                Console.WriteLine("1. View All Buses");
                Console.WriteLine("2. Update Bus Fare");
                Console.WriteLine("3. View All Bookings");
                Console.WriteLine("4. Back to Main Menu");
                choice = ReadInt("Enter your choice: ");

                if (choice == 1)
                {
                    ShowBuses(managerService.GetAllBuses());
                }
                else if (choice == 2)
                {
                    int busId = ReadInt("Enter Bus ID: ");
                    Bus? bus = managerService.GetBusById(busId);

                    if (bus == null)
                    {
                        Console.WriteLine("Bus not found!");
                    }
                    else
                    {
                        Console.WriteLine("Current fare: Rs. " + bus.Fare);
                        decimal newFare = ReadDecimal("Enter New Fare: ");

                        if (newFare <= 0)
                        {
                            Console.WriteLine("Fare must be greater than zero!");
                        }
                        else
                        {
                            managerService.UpdateBusFare(busId, newFare);
                            Console.WriteLine("Fare updated successfully.");
                        }
                    }
                }
                else if (choice == 3)
                {
                    ShowTickets(managerService.GetAllTickets(), true);
                }
                else if (choice != 4)
                {
                    Console.WriteLine("Invalid choice!");
                }

            } while (choice != 4);
        }

        // ================= CUSTOMER =================
        private void CustomerMenu()
        {
            int choice;
            do
            {
                Console.WriteLine("\n===== CUSTOMER MENU =====");
                Console.WriteLine("1. Sign Up");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Back to Main Menu");
                choice = ReadInt("Enter your choice: ");

                if (choice == 1)
                {
                    string name = ReadText("Enter Name: ");
                    string username = ReadText("Enter Username: ");
                    string password = ReadText("Enter Password: ");

                    if (password.Length < 6)
                    {
                        Console.WriteLine("Password must be at least 6 characters!");
                    }
                    else if (customerService.SignUp(name, username, password))
                    {
                        Console.WriteLine("Signup successful!");
                    }
                    else
                    {
                        Console.WriteLine("Username already exists!");
                    }
                }
                else if (choice == 2)
                {
                    string username = ReadText("Enter Username: ");
                    string password = ReadText("Enter Password: ");

                    Customer? customer = customerService.Login(username, password);

                    if (customer != null)
                    {
                        Console.WriteLine("Login successful!");
                        CustomerDashboard(customer);
                    }
                    else
                    {
                        Console.WriteLine("Invalid username or password!");
                    }
                }
                else if (choice != 3)
                {
                    Console.WriteLine("Invalid choice!");
                }

            } while (choice != 3);
        }

        private void CustomerDashboard(Customer customer)
        {
            int choice;
            do
            {
                Console.WriteLine("\n===== CUSTOMER DASHBOARD =====");
                Console.WriteLine("Welcome, " + customer.Name);
                Console.WriteLine("1. View All Buses");
                Console.WriteLine("2. Book Ticket");
                Console.WriteLine("3. View My Tickets");
                Console.WriteLine("4. Cancel Ticket");
                Console.WriteLine("5. Search Bus");
                Console.WriteLine("6. Logout");
                choice = ReadInt("Enter your choice: ");

                if (choice == 1)
                {
                    ShowBuses(customerService.GetAvailableBuses());
                }
                else if (choice == 2)
                {
                    BookTicket(customer);
                }
                else if (choice == 3)
                {
                    ShowTickets(customerService.GetMyTickets(customer.CustomerId), false);
                }
                else if (choice == 4)
                {
                    CancelTicket(customer);
                }
                else if (choice == 5)
                {
                    SearchBuses();
                }
                else if (choice != 6)
                {
                    Console.WriteLine("Invalid choice!");
                }

            } while (choice != 6);
        }

        private void BookTicket(Customer customer)
        {
            ShowBuses(customerService.GetAvailableBuses());

            int busId = ReadInt("Enter Bus ID: ");
            Bus? bus = customerService.GetBusById(busId);

            if (bus == null)
            {
                Console.WriteLine("Bus not found!");
                return;
            }

            List<int> bookedSeats = customerService.GetBookedSeats(busId);
            Console.WriteLine("Already booked seats: " +
                (bookedSeats.Count == 0 ? "none" : string.Join(", ", bookedSeats)));

            int seat = ReadInt("Enter Seat Number (1-" + bus.TotalSeats + "): ");

            if (seat <= 0 || seat > bus.TotalSeats)
            {
                Console.WriteLine("Invalid seat number!");
                return;
            }

            Ticket ticket = new Ticket(0, busId, customer.CustomerId, customer.Name, seat, bus.Fare);

            if (customerService.BookTicket(ticket))
            {
                Console.WriteLine("Ticket booked successfully! Fare: Rs. " + bus.Fare);
            }
            else
            {
                Console.WriteLine("Sorry! This seat is already booked on this bus.");
            }
        }

        private void CancelTicket(Customer customer)
        {
            ShowTickets(customerService.GetMyTickets(customer.CustomerId), false);

            int ticketId = ReadInt("Enter Ticket ID to cancel: ");

            if (customerService.CancelTicket(ticketId, customer.CustomerId))
            {
                Console.WriteLine("Ticket cancelled successfully.");
            }
            else
            {
                Console.WriteLine("Ticket not found in your bookings.");
            }
        }

        private void SearchBuses()
        {
            Console.WriteLine("\n===== SEARCH BUS =====");
            Console.WriteLine("1. Search by Name");
            Console.WriteLine("2. Search by Category (City / Route)");
            Console.WriteLine("3. Alphabetical (A to Z)");
            int option = ReadInt("Which search do you want to use? ");

            string text = "";

            if (option == 1)
            {
                text = ReadText("Enter bus name: ");
            }
            else if (option == 2)
            {
                text = ReadText("Enter city name (e.g. Lahore): ");
            }
            else if (option != 3)
            {
                Console.WriteLine("Invalid choice!");
                return;
            }

            ShowBuses(customerService.SearchBuses(option, text));
        }

        // ================= DISPLAY =================
        private void ShowBuses(List<Bus> buses)
        {
            if (buses.Count == 0)
            {
                Console.WriteLine("No bus found.");
                return;
            }

            foreach (Bus bus in buses)
            {
                Console.WriteLine(
                    bus.BusId + " - " + bus.BusName + " - " +
                    bus.Source + " to " + bus.Destination +
                    " - Rs. " + bus.Fare + " - Seats: " + bus.TotalSeats);
            }
        }

        private void ShowTickets(List<Ticket> tickets, bool showCustomer)
        {
            if (tickets.Count == 0)
            {
                Console.WriteLine("No tickets found.");
                return;
            }

            foreach (Ticket ticket in tickets)
            {
                Console.WriteLine(
                    "Ticket ID: " + ticket.TicketId +
                    " | Bus ID: " + ticket.BusId +
                    (showCustomer ? " | Customer: " + ticket.CustomerName : "") +
                    " | Seat: " + ticket.SeatNumber +
                    " | Fare: Rs. " + ticket.Fare);
            }
        }

        // ================= INPUT (galat input par crash nahi hota) =================
        private string ReadText(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? text = Console.ReadLine();

                if (text == null)
                {
                    Environment.Exit(0);   // input band ho gaya
                }

                if (text.Trim() != "")
                {
                    return text.Trim();
                }

                Console.WriteLine("This field cannot be empty.");
            }
        }

        private int ReadInt(string message)
        {
            while (true)
            {
                string text = ReadText(message);

                if (int.TryParse(text, out int number))
                {
                    return number;
                }

                Console.WriteLine("Please enter a valid number.");
            }
        }

        private decimal ReadDecimal(string message)
        {
            while (true)
            {
                string text = ReadText(message);

                if (decimal.TryParse(text, System.Globalization.NumberStyles.Number,
                    System.Globalization.CultureInfo.InvariantCulture, out decimal number))
                {
                    return number;
                }

                Console.WriteLine("Please enter a valid amount.");
            }
        }
    }
}
