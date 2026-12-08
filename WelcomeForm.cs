using BusTicketManagementSystem.BUSINESS;
using BusTicketManagementSystem.MODEL;
using BusTicketManagementSystem.UI;
using System;
using System.Linq;
using System.Windows.Forms;

namespace BusTicketManagementSystem
{
    public partial class WelcomeForm : Form
    {
        private readonly AdminService adminService;
        private readonly ManagerService managerService;
        private readonly CustomerService customerService;
        public WelcomeForm(AdminService a, ManagerService m, CustomerService c)
        {
            InitializeComponent(); FormStyle.Prepare(this, "Welcome - Bus Ticket Management System");
            adminService=a; managerService=m; customerService=c;
            FormStyle.StyleButton(btnAdmin); FormStyle.StyleButton(btnManager); FormStyle.StyleButton(btnCustomer);
            btnAdmin.Click += (s,e) => { Hide(); using var f=new AdminLoginForm(adminService); f.ShowDialog(); Show(); };
            btnManager.Click += (s,e) => { Hide(); using var f=new ManagerLoginForm(managerService); f.ShowDialog(); Show(); };
            btnCustomer.Click += (s,e) => { Hide(); using var f=new CustomerLoginForm(customerService); f.ShowDialog(); Show(); };
        }
    }
}
