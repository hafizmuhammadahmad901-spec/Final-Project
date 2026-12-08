using BusTicketManagementSystem.BUSINESS;
using BusTicketManagementSystem.MODEL;
using BusTicketManagementSystem.UI;
using System;
using System.Linq;
using System.Windows.Forms;

namespace BusTicketManagementSystem
{
    public partial class ManagerForm : Form
    {
        private readonly ManagerService service;
        public ManagerForm(ManagerService value)
        {
            InitializeComponent(); FormStyle.Prepare(this,"Manager Dashboard"); service=value;
            foreach(var b in new[]{btnUpdateFare,btnRefresh,btnLogout}) FormStyle.StyleButton(b);
            btnUpdateFare.Click += UpdateFare_Click; btnRefresh.Click += (s,e)=>LoadData(); btnLogout.Click += (s,e)=>Close(); LoadData();
        }
        private void LoadData() { try { gridBuses.DataSource=service.GetAllBuses(); gridTickets.DataSource=service.GetAllTickets(); } catch(Exception ex) { MessageBox.Show("Could not load data: "+ex.Message); } }
        private void UpdateFare_Click(object? sender, EventArgs e)
        {
            if(!int.TryParse(txtBusId.Text,out int id) || !decimal.TryParse(txtNewFare.Text,out decimal fare) || fare<=0) { MessageBox.Show("Enter a valid Bus ID and fare."); return; }
            try { if(service.GetBusById(id)==null) { MessageBox.Show("Bus ID not found."); return; } service.UpdateBusFare(id,fare); MessageBox.Show("Fare updated."); txtBusId.Clear(); txtNewFare.Clear(); LoadData(); }
            catch(Exception ex) { MessageBox.Show("Could not update fare: "+ex.Message); }
        }
    }
}
