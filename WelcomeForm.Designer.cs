namespace BusTicketManagementSystem
{
    partial class WelcomeForm
    {
        private System.ComponentModel.IContainer components = null!;
        private Label lblTitle = null!;
        private Label lblInfo = null!;
        private Button btnAdmin = null!;
        private Button btnManager = null!;
        private Button btnCustomer = null!;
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
            lblTitle.Text = "BUS TICKET MANAGEMENT SYSTEM";
            lblTitle.Location = new Point(30, 25);
            lblTitle.Size = new Size(800, 45);
            Controls.Add(lblTitle);
            lblInfo = new Label();
            lblInfo.Name = "lblInfo";
            lblInfo.Text = "Welcome! Please select your user type.";
            lblInfo.Location = new Point(30, 90);
            lblInfo.Size = new Size(800, 30);
            Controls.Add(lblInfo);
            btnAdmin = new Button();
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Text = "Admin Login";
            btnAdmin.Location = new Point(130, 190);
            btnAdmin.Size = new Size(180, 55);
            Controls.Add(btnAdmin);
            btnManager = new Button();
            btnManager.Name = "btnManager";
            btnManager.Text = "Manager Login";
            btnManager.Location = new Point(360, 190);
            btnManager.Size = new Size(180, 55);
            Controls.Add(btnManager);
            btnCustomer = new Button();
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Text = "Customer Login / Sign Up";
            btnCustomer.Location = new Point(590, 190);
            btnCustomer.Size = new Size(200, 55);
            Controls.Add(btnCustomer);
            ClientSize = new Size(880, 570);
            Text = "WelcomeForm";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;
            Font = new Font("Segoe UI", 10);
            ResumeLayout(false);
        }
    }
}
