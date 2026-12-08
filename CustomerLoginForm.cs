using BusTicketManagementSystem.BUSINESS;
using BusTicketManagementSystem.MODEL;
using BusTicketManagementSystem.UI;
using System;
using System.Linq;
using System.Windows.Forms;

namespace BusTicketManagementSystem
{
    public partial class CustomerLoginForm : Form
    {
        private readonly CustomerService service;
        public CustomerLoginForm(CustomerService value)
        {
            InitializeComponent(); FormStyle.Prepare(this, "Customer Login"); service=value;
            FormStyle.StyleButton(btnLogin); FormStyle.StyleButton(btnSignup); FormStyle.StyleButton(btnBack);
            btnLogin.Click += Login_Click;
            btnSignup.Click += (s,e) => { using var f=new CustomerSignupForm(service); f.ShowDialog(); };
            btnBack.Click += (s,e) => Close();
        }
        private void Login_Click(object? sender, EventArgs e)
        {
            try { var customer=service.Login(txtUsername.Text.Trim(), txtPassword.Text); if(customer==null) { MessageBox.Show("Invalid username or password."); return; } Hide(); using var f=new CustomerForm(service,customer); f.ShowDialog(); Close(); }
            catch(Exception ex) { MessageBox.Show("Database error: "+ex.Message); }
        }
    }
}
