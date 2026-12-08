using BusTicketManagementSystem.BUSINESS;
using BusTicketManagementSystem.MODEL;
using BusTicketManagementSystem.UI;
using System;
using System.Linq;
using System.Windows.Forms;

namespace BusTicketManagementSystem
{
    public partial class CustomerForm : Form
    {
        private readonly CustomerService service;
        private readonly Customer customer;
        public CustomerForm(CustomerService value, Customer loggedInCustomer)
        {
            InitializeComponent(); FormStyle.Prepare(this,"Customer Dashboard"); service=value; customer=loggedInCustomer;
            lblTitle.Text="CUSTOMER DASHBOARD - Welcome, "+customer.Name;
            foreach(var b in new[]{btnSearch,btnShowAll,btnBook,btnRefreshTickets,btnCancel,btnLogout}) FormStyle.StyleButton(b);
            btnSearch.Click += (s,e)=>SearchBuses(); btnShowAll.Click += (s,e)=>LoadBuses(); btnBook.Click += Book_Click; btnRefreshTickets.Click += (s,e)=>LoadTickets(); btnCancel.Click += Cancel_Click; btnLogout.Click += (s,e)=>Close();
            LoadBuses(); LoadTickets();
        }
        private void LoadBuses() { try { gridBuses.DataSource=service.GetAvailableBuses(); } catch(Exception ex) { MessageBox.Show("Could not load buses: "+ex.Message); } }
        private void SearchBuses() { try { gridBuses.DataSource=service.SearchBuses(1,txtSearch.Text.Trim()); } catch(Exception ex) { MessageBox.Show(ex.Message); } }
        private void LoadTickets() { try { gridTickets.DataSource=service.GetMyTickets(customer.CustomerId); } catch(Exception ex) { MessageBox.Show("Could not load tickets: "+ex.Message); } }
        private void Book_Click(object? sender, EventArgs e)
        {
            if(!int.TryParse(txtBusId.Text,out int busId) || !int.TryParse(txtSeat.Text,out int seat) || seat<=0) { MessageBox.Show("Enter a valid Bus ID and seat number."); return; }
            try { var bus=service.GetBusById(busId); if(bus==null) { MessageBox.Show("Bus ID not found."); return; } if(seat>bus.TotalSeats) { MessageBox.Show("Seat number is greater than total seats."); return; } bool booked=service.BookTicket(new Ticket(0,busId,customer.CustomerId,customer.Name,seat,bus.Fare)); if(booked) { MessageBox.Show("Ticket booked successfully."); LoadTickets(); } else MessageBox.Show("This seat is already booked."); }
            catch(Exception ex) { MessageBox.Show("Booking failed: "+ex.Message); }
        }
        private void Cancel_Click(object? sender, EventArgs e)
        {
            if(gridTickets.CurrentRow==null) { MessageBox.Show("Select a ticket first."); return; }
            int ticketId=Convert.ToInt32(gridTickets.CurrentRow.Cells["TicketId"].Value);
            try { if(service.CancelTicket(ticketId,customer.CustomerId)) { MessageBox.Show("Ticket cancelled."); LoadTickets(); } else MessageBox.Show("Ticket could not be cancelled."); }
            catch(Exception ex) { MessageBox.Show("Cancellation failed: "+ex.Message); }
        }
    }
}
