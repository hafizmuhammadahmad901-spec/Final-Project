using BusTicketManagementSystem.UI;

namespace BusTicketManagementSystem
{
    partial class ManagerForm
    {
        private System.ComponentModel.IContainer components = null!;
        private Label lblTitle = null!;
        private Label lblFareInfo = null!;
        private Label lblBusId = null!;
        private TextBox txtBusId = null!;
        private Label lblNewFare = null!;
        private TextBox txtNewFare = null!;
        private Button btnUpdateFare = null!;
        private Button btnRefresh = null!;
        private DataGridView gridBuses = null!;
        private Label lblTickets = null!;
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
            lblTitle.Text = "MANAGER DASHBOARD";
            lblTitle.Location = new Point(20, 15);
            lblTitle.Size = new Size(800, 35);
            Controls.Add(lblTitle);
            lblFareInfo = new Label();
            lblFareInfo.Name = "lblFareInfo";
            lblFareInfo.Text = "Select a bus and enter its new fare.";
            lblFareInfo.Location = new Point(25, 75);
            lblFareInfo.Size = new Size(500, 28);
            Controls.Add(lblFareInfo);
            lblBusId = new Label();
            lblBusId.Name = "lblBusId";
            lblBusId.Text = "Bus ID";
            lblBusId.Location = new Point(25, 120);
            lblBusId.Size = new Size(70, 28);
            Controls.Add(lblBusId);
            txtBusId = new TextBox();
            txtBusId.Name = "txtBusId";
            txtBusId.Location = new Point(100, 120);
            txtBusId.Size = new Size(100, 28);
            Controls.Add(txtBusId);
            lblNewFare = new Label();
            lblNewFare.Name = "lblNewFare";
            lblNewFare.Text = "New Fare";
            lblNewFare.Location = new Point(230, 120);
            lblNewFare.Size = new Size(85, 28);
            Controls.Add(lblNewFare);
            txtNewFare = new TextBox();
            txtNewFare.Name = "txtNewFare";
            txtNewFare.Location = new Point(320, 120);
            txtNewFare.Size = new Size(120, 28);
            Controls.Add(txtNewFare);
            btnUpdateFare = new Button();
            btnUpdateFare.Name = "btnUpdateFare";
            btnUpdateFare.Text = "Update Fare";
            btnUpdateFare.Location = new Point(470, 115);
            btnUpdateFare.Size = new Size(140, 38);
            Controls.Add(btnUpdateFare);
            btnRefresh = new Button();
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Text = "Refresh Buses";
            btnRefresh.Location = new Point(650, 115);
            btnRefresh.Size = new Size(150, 38);
            Controls.Add(btnRefresh);
            gridBuses = new DataGridView();
            gridBuses.Name = "gridBuses";
            gridBuses.Location = new Point(25, 175);
            gridBuses.Size = new Size(820, 145);
            FormStyle.StyleGrid(gridBuses);
            Controls.Add(gridBuses);
            lblTickets = new Label();
            lblTickets.Name = "lblTickets";
            lblTickets.Text = "All Tickets";
            lblTickets.Location = new Point(25, 340);
            lblTickets.Size = new Size(400, 28);
            Controls.Add(lblTickets);
            gridTickets = new DataGridView();
            gridTickets.Name = "gridTickets";
            gridTickets.Location = new Point(25, 375);
            gridTickets.Size = new Size(820, 130);
            FormStyle.StyleGrid(gridTickets);
            Controls.Add(gridTickets);
            btnLogout = new Button();
            btnLogout.Name = "btnLogout";
            btnLogout.Text = "Logout";
            btnLogout.Location = new Point(25, 520);
            btnLogout.Size = new Size(110, 35);
            Controls.Add(btnLogout);
            ClientSize = new Size(880, 570);
            Text = "ManagerForm";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;
            Font = new Font("Segoe UI", 10);
            ResumeLayout(false);
        }
    }
}
