using BusTicketManagementSystem.UI;

namespace BusTicketManagementSystem
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null!;
        private Label lblTitle = null!;
        private Label lblBusName = null!;
        private TextBox txtBusName = null!;
        private Label lblSource = null!;
        private TextBox txtSource = null!;
        private Label lblDestination = null!;
        private TextBox txtDestination = null!;
        private Label lblFare = null!;
        private TextBox txtFare = null!;
        private Label lblSeats = null!;
        private TextBox txtSeats = null!;
        private Button btnAddBus = null!;
        private Button btnRefreshBuses = null!;
        private DataGridView gridBuses = null!;
        private Label lblTickets = null!;
        private Button btnRefreshTickets = null!;
        private DataGridView gridTickets = null!;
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
            lblTitle.Text = "ADMIN DASHBOARD";
            lblTitle.Location = new Point(20, 15);
            lblTitle.Size = new Size(800, 35);
            Controls.Add(lblTitle);
            lblBusName = new Label();
            lblBusName.Name = "lblBusName";
            lblBusName.Text = "Bus Name";
            lblBusName.Location = new Point(25, 75);
            lblBusName.Size = new Size(100, 28);
            Controls.Add(lblBusName);
            txtBusName = new TextBox();
            txtBusName.Name = "txtBusName";
            txtBusName.Location = new Point(130, 75);
            txtBusName.Size = new Size(160, 28);
            Controls.Add(txtBusName);
            lblSource = new Label();
            lblSource.Name = "lblSource";
            lblSource.Text = "From";
            lblSource.Location = new Point(310, 75);
            lblSource.Size = new Size(55, 28);
            Controls.Add(lblSource);
            txtSource = new TextBox();
            txtSource.Name = "txtSource";
            txtSource.Location = new Point(365, 75);
            txtSource.Size = new Size(130, 28);
            Controls.Add(txtSource);
            lblDestination = new Label();
            lblDestination.Name = "lblDestination";
            lblDestination.Text = "To";
            lblDestination.Location = new Point(510, 75);
            lblDestination.Size = new Size(35, 28);
            Controls.Add(lblDestination);
            txtDestination = new TextBox();
            txtDestination.Name = "txtDestination";
            txtDestination.Location = new Point(550, 75);
            txtDestination.Size = new Size(130, 28);
            Controls.Add(txtDestination);
            lblFare = new Label();
            lblFare.Name = "lblFare";
            lblFare.Text = "Fare";
            lblFare.Location = new Point(25, 120);
            lblFare.Size = new Size(55, 28);
            Controls.Add(lblFare);
            txtFare = new TextBox();
            txtFare.Name = "txtFare";
            txtFare.Location = new Point(85, 120);
            txtFare.Size = new Size(100, 28);
            Controls.Add(txtFare);
            lblSeats = new Label();
            lblSeats.Name = "lblSeats";
            lblSeats.Text = "Total Seats";
            lblSeats.Location = new Point(205, 120);
            lblSeats.Size = new Size(95, 28);
            Controls.Add(lblSeats);
            txtSeats = new TextBox();
            txtSeats.Name = "txtSeats";
            txtSeats.Location = new Point(305, 120);
            txtSeats.Size = new Size(80, 28);
            Controls.Add(txtSeats);
            btnAddBus = new Button();
            btnAddBus.Name = "btnAddBus";
            btnAddBus.Text = "Add Bus";
            btnAddBus.Location = new Point(410, 115);
            btnAddBus.Size = new Size(120, 38);
            Controls.Add(btnAddBus);
            btnRefreshBuses = new Button();
            btnRefreshBuses.Name = "btnRefreshBuses";
            btnRefreshBuses.Text = "Refresh Buses";
            btnRefreshBuses.Location = new Point(550, 115);
            btnRefreshBuses.Size = new Size(140, 38);
            Controls.Add(btnRefreshBuses);
            gridBuses = new DataGridView();
            gridBuses.Name = "gridBuses";
            gridBuses.Location = new Point(25, 175);
            gridBuses.Size = new Size(820, 155);
            FormStyle.StyleGrid(gridBuses);
            Controls.Add(gridBuses);
            lblTickets = new Label();
            lblTickets.Name = "lblTickets";
            lblTickets.Text = "All Booked Tickets";
            lblTickets.Location = new Point(25, 345);
            lblTickets.Size = new Size(400, 28);
            Controls.Add(lblTickets);
            btnRefreshTickets = new Button();
            btnRefreshTickets.Name = "btnRefreshTickets";
            btnRefreshTickets.Text = "Refresh Tickets";
            btnRefreshTickets.Location = new Point(690, 340);
            btnRefreshTickets.Size = new Size(155, 38);
            Controls.Add(btnRefreshTickets);
            gridTickets = new DataGridView();
            gridTickets.Name = "gridTickets";
            gridTickets.Location = new Point(25, 385);
            gridTickets.Size = new Size(820, 125);
            FormStyle.StyleGrid(gridTickets);
            Controls.Add(gridTickets);
            btnLogout = new Button();
            btnLogout.Name = "btnLogout";
            btnLogout.Text = "Logout";
            btnLogout.Location = new Point(25, 520);
            btnLogout.Size = new Size(110, 35);
            Controls.Add(btnLogout);
            ClientSize = new Size(880, 570);
            Text = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;
            Font = new Font("Segoe UI", 10);
            ResumeLayout(false);
        }
    }
}
