namespace BusTicketManagementSystem
{
    partial class CustomerSignupForm
    {
        private System.ComponentModel.IContainer components = null!;
        private Label lblTitle = null!;
        private Label lblName = null!;
        private TextBox txtName = null!;
        private Label lblUser = null!;
        private TextBox txtUsername = null!;
        private Label lblPass = null!;
        private TextBox txtPassword = null!;
        private Button btnCreate = null!;
        private Button btnBack = null!;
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
            lblTitle.Text = "CUSTOMER REGISTRATION";
            lblTitle.Location = new Point(30, 25);
            lblTitle.Size = new Size(700, 40);
            Controls.Add(lblTitle);
            lblName = new Label();
            lblName.Name = "lblName";
            lblName.Text = "Full Name";
            lblName.Location = new Point(100, 110);
            lblName.Size = new Size(130, 30);
            Controls.Add(lblName);
            txtName = new TextBox();
            txtName.Name = "txtName";
            txtName.Location = new Point(260, 110);
            txtName.Size = new Size(260, 30);
            Controls.Add(txtName);
            lblUser = new Label();
            lblUser.Name = "lblUser";
            lblUser.Text = "Username";
            lblUser.Location = new Point(100, 160);
            lblUser.Size = new Size(130, 30);
            Controls.Add(lblUser);
            txtUsername = new TextBox();
            txtUsername.Name = "txtUsername";
            txtUsername.Location = new Point(260, 160);
            txtUsername.Size = new Size(260, 30);
            Controls.Add(txtUsername);
            lblPass = new Label();
            lblPass.Name = "lblPass";
            lblPass.Text = "Password";
            lblPass.Location = new Point(100, 210);
            lblPass.Size = new Size(130, 30);
            Controls.Add(lblPass);
            txtPassword = new TextBox();
            txtPassword.Name = "txtPassword";
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Location = new Point(260, 210);
            txtPassword.Size = new Size(260, 30);
            Controls.Add(txtPassword);
            btnCreate = new Button();
            btnCreate.Name = "btnCreate";
            btnCreate.Text = "Create Account";
            btnCreate.Location = new Point(260, 275);
            btnCreate.Size = new Size(150, 42);
            Controls.Add(btnCreate);
            btnBack = new Button();
            btnBack.Name = "btnBack";
            btnBack.Text = "Back to Login";
            btnBack.Location = new Point(430, 275);
            btnBack.Size = new Size(150, 42);
            Controls.Add(btnBack);
            ClientSize = new Size(880, 570);
            Text = "CustomerSignupForm";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;
            Font = new Font("Segoe UI", 10);
            ResumeLayout(false);
        }
    }
}
