using BusTicketManagementSystem.BUSINESS;
using BusTicketManagementSystem.MODEL;
using BusTicketManagementSystem.UI;
using System;
using System.Linq;
using System.Windows.Forms;

namespace BusTicketManagementSystem
{
    public partial class CustomerSignupForm : Form
    {
        private readonly CustomerService service;
        public CustomerSignupForm(CustomerService value)
        {
            InitializeComponent(); FormStyle.Prepare(this, "Customer Registration"); service=value;
            FormStyle.StyleButton(btnCreate); FormStyle.StyleButton(btnBack);
            btnCreate.Click += Create_Click; btnBack.Click += (s,e) => Close();
        }
        private void Create_Click(object? sender, EventArgs e)
        {
            if(txtName.Text.Trim()=="" || txtUsername.Text.Trim()=="" || txtPassword.Text=="") { MessageBox.Show("Please fill all fields."); return; }
            try { if(service.SignUp(txtName.Text.Trim(),txtUsername.Text.Trim(),txtPassword.Text)) { MessageBox.Show("Account created. You can now login."); Close(); } else MessageBox.Show("This username is already used."); }
            catch(Exception ex) { MessageBox.Show("Database error: "+ex.Message); }
        }
    }
}
