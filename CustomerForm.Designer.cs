using BusTicketManagementSystem.UI;

namespace BusTicketManagementSystem
{
    partial class CustomerForm
    {
        private System.ComponentModel.IContainer components = null!;
        private Label lblTitle = null!;
        private Label lblSearch = null!;
        private TextBox txtSearch = null!;
        private Button btnSearch = null!;
        private Button btnShowAll = null!;
        private DataGridView gridBuses = null!;
        private Label lblBusId = null!;
        private TextBox txtBusId = null!;
        private Label lblSeat = null!;
        private TextBox txtSeat = null!;
        private Button btnBook = null!;
        private Label lblMyTickets = null!;
        private Button btnRefreshTickets = null!;
        private DataGridView gridTickets = null!;
        private Button btnCancel = null!;
        private Button btnLogout = null!;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            SuspendLayout();
            lblTitle = new Label();
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "CUSTOMER DASHBOARD";
            lblTitle.Location = new Point(20, 15);
            lblTitle.Size = new Size(800, 35);
            Controls.Add(lblTitle);
            lblSearch = new Label();
            lblSearch.Name = "lblSearch";
            lblSearch.Text = "Search bus by name";
            lblSearch.Location = new Point(25, 70);
            lblSearch.Size = new Size(160, 28);
            Controls.Add(lblSearch);
            txtSearch = new TextBox();
            txtSearch.Name = "txtSearch";
            txtSearch.Location = new Point(190, 70);
            txtSearch.Size = new Size(180, 28);
            Controls.Add(txtSearch);
            btnSearch = new Button();
            btnSearch.Name = "btnSearch";
            btnSearch.Text = "Search";
            btnSearch.Location = new Point(385, 65);
            btnSearch.Size = new Size(100, 38);
            Controls.Add(btnSearch);
            btnShowAll = new Button();
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Text = "Show All Buses";
            btnShowAll.Location = new Point(500, 65);
            btnShowAll.Size = new Size(135, 38);
            Controls.Add(btnShowAll);
            gridBuses = new DataGridView();
            gridBuses.Name = "gridBuses";
            gridBuses.Location = new Point(25, 120);
            gridBuses.Size = new Size(820, 150);
            FormStyle.StyleGrid(gridBuses);
            Controls.Add(gridBuses);
            lblBusId = new Label();
            lblBusId.Name = "lblBusId";
            lblBusId.Text = "Bus ID";
            lblBusId.Location = new Point(25, 290);
            lblBusId.Size = new Size(65, 28);
            Controls.Add(lblBusId);
            txtBusId = new TextBox();
            txtBusId.Name = "txtBusId";
            txtBusId.Location = new Point(95, 290);
            txtBusId.Size = new Size(90, 28);
            Controls.Add(txtBusId);
            lblSeat = new Label();
            lblSeat.Name = "lblSeat";
            lblSeat.Text = "Seat Number";
            lblSeat.Location = new Point(210, 290);
            lblSeat.Size = new Size(110, 28);
            Controls.Add(lblSeat);
            txtSeat = new TextBox();
            txtSeat.Name = "txtSeat";
            txtSeat.Location = new Point(325, 290);
            txtSeat.Size = new Size(80, 28);
            Controls.Add(txtSeat);
            btnBook = new Button();
            btnBook.Name = "btnBook";
            btnBook.Text = "Book Ticket";
            btnBook.Location = new Point(430, 285);
            btnBook.Size = new Size(130, 38);
            Controls.Add(btnBook);
            lblMyTickets = new Label();
            lblMyTickets.Name = "lblMyTickets";
            lblMyTickets.Text = "My Tickets";
            lblMyTickets.Location = new Point(25, 345);
            lblMyTickets.Size = new Size(300, 28);
            Controls.Add(lblMyTickets);
            btnRefreshTickets = new Button();
            btnRefreshTickets.Name = "btnRefreshTickets";
            btnRefreshTickets.Text = "Refresh Tickets";
            btnRefreshTickets.Location = new Point(690, 340);
            btnRefreshTickets.Size = new Size(155, 38);
            Controls.Add(btnRefreshTickets);
            gridTickets = new DataGridView();
            gridTickets.Name = "gridTickets";
            gridTickets.Location = new Point(25, 380);
            gridTickets.Size = new Size(820, 115);
            FormStyle.StyleGrid(gridTickets);
            Controls.Add(gridTickets);
            btnCancel = new Button();
            btnCancel.Name = "btnCancel";
            btnCancel.Text = "Cancel Selected Ticket";
            btnCancel.Location = new Point(25, 510);
            btnCancel.Size = new Size(190, 38);
            Controls.Add(btnCancel);
            btnLogout = new Button();
            btnLogout.Name = "btnLogout";
            btnLogout.Text = "Logout";
            btnLogout.Location = new Point(700, 510);
            btnLogout.Size = new Size(110, 38);
            Controls.Add(btnLogout);
            ClientSize = new Size(880, 570);
            Text = "CustomerForm";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;
            Font = new Font("Segoe UI", 10);
            ResumeLayout(false);
        }
    }
}
