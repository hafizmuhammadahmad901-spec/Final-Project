using BusTicketManagementSystem.BUSINESS;
using BusTicketManagementSystem.MODEL;
using BusTicketManagementSystem.UI;
using System;
using System.Linq;
using System.Windows.Forms;

namespace BusTicketManagementSystem
{
    public partial class AdminLoginForm : Form
    {
        private readonly AdminService service;
        public AdminLoginForm(AdminService value)
        {
            InitializeComponent(); FormStyle.Prepare(this, "Admin Login"); service=value;
            FormStyle.StyleButton(btnLogin); FormStyle.StyleButton(btnBack);
            btnLogin.Click += Login_Click; btnBack.Click += (s,e) => Close();
        }
        private void Login_Click(object? sender, EventArgs e)
        {
            if (service.Login(txtUsername.Text.Trim(), txtPassword.Text))
            {
                Hide(); using var dashboard = new AdminForm(service); dashboard.ShowDialog(); Close();
            }
            else MessageBox.Show("Invalid username or password.");
        }
    }
}
