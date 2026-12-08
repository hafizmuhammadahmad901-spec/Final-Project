using BusTicketManagementSystem.BUSINESS;
using BusTicketManagementSystem.MODEL;
using BusTicketManagementSystem.UI;
using System;
using System.Linq;
using System.Windows.Forms;

namespace BusTicketManagementSystem
{
    public partial class AdminForm : Form
    {
        private readonly AdminService service;
        public AdminForm(AdminService value)
        {
            InitializeComponent(); FormStyle.Prepare(this,"Admin Dashboard"); service=value;
            foreach(var b in new[]{btnAddBus,btnRefreshBuses,btnRefreshTickets,btnLogout}) FormStyle.StyleButton(b);
            btnAddBus.Click += AddBus_Click; btnRefreshBuses.Click += (s,e)=>LoadBuses(); btnRefreshTickets.Click += (s,e)=>LoadTickets(); btnLogout.Click += (s,e)=>Close();
            LoadBuses(); LoadTickets();
        }
        private void LoadBuses() { try { gridBuses.DataSource=service.GetAllBuses(); } catch(Exception ex) { MessageBox.Show("Could not load buses: "+ex.Message); } }
        private void LoadTickets() { try { gridTickets.DataSource=service.GetAllTickets(); } catch(Exception ex) { MessageBox.Show("Could not load tickets: "+ex.Message); } }
        private void AddBus_Click(object? sender, EventArgs e)
        {
            if(txtBusName.Text.Trim()=="" || txtSource.Text.Trim()=="" || txtDestination.Text.Trim()=="" || !decimal.TryParse(txtFare.Text,out decimal fare) || !int.TryParse(txtSeats.Text,out int seats) || fare<=0 || seats<=0) { MessageBox.Show("Enter valid bus details, fare and seats."); return; }
            try { service.AddBus(new Bus(0,txtBusName.Text.Trim(),txtSource.Text.Trim(),txtDestination.Text.Trim(),fare,seats)); MessageBox.Show("Bus added successfully."); txtBusName.Clear(); txtSource.Clear(); txtDestination.Clear(); txtFare.Clear(); txtSeats.Clear(); LoadBuses(); }
            catch(Exception ex) { MessageBox.Show("Could not add bus: "+ex.Message); }
        }
    }
}
