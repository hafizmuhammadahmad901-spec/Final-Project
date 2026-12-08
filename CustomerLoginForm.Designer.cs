namespace BusTicketManagementSystem
{
    partial class CustomerLoginForm
    {
        private System.ComponentModel.IContainer components = null!;
        private Label lblTitle = null!;
        private Label lblUser = null!;
        private TextBox txtUsername = null!;
        private Label lblPass = null!;
        private TextBox txtPassword = null!;
        private Button btnLogin = null!;
        private Button btnSignup = null!;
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
            lblTitle.Text = "CUSTOMER LOGIN";
            lblTitle.Location = new Point(30, 25);
            lblTitle.Size = new Size(600, 40);
            Controls.Add(lblTitle);
            lblUser = new Label();
            lblUser.Name = "lblUser";
            lblUser.Text = "Username";
            lblUser.Location = new Point(100, 120);
            lblUser.Size = new Size(120, 30);
            Controls.Add(lblUser);
            txtUsername = new TextBox();
            txtUsername.Name = "txtUsername";
            txtUsername.Location = new Point(250, 120);
            txtUsername.Size = new Size(250, 30);
            Controls.Add(txtUsername);
            lblPass = new Label();
            lblPass.Name = "lblPass";
            lblPass.Text = "Password";
            lblPass.Location = new Point(100, 175);
            lblPass.Size = new Size(120, 30);
            Controls.Add(lblPass);
            txtPassword = new TextBox();
            txtPassword.Name = "txtPassword";
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Location = new Point(250, 175);
            txtPassword.Size = new Size(250, 30);
            Controls.Add(txtPassword);
            btnLogin = new Button();
            btnLogin.Name = "btnLogin";
            btnLogin.Text = "Login";
            btnLogin.Location = new Point(250, 240);
            btnLogin.Size = new Size(120, 40);
            Controls.Add(btnLogin);
            btnSignup = new Button();
            btnSignup.Name = "btnSignup";
            btnSignup.Text = "Create Account";
            btnSignup.Location = new Point(390, 240);
            btnSignup.Size = new Size(150, 40);
            Controls.Add(btnSignup);
            btnBack = new Button();
            btnBack.Name = "btnBack";
            btnBack.Text = "Back";
            btnBack.Location = new Point(560, 240);
            btnBack.Size = new Size(100, 40);
            Controls.Add(btnBack);
            ClientSize = new Size(880, 570);
            Text = "CustomerLoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;
            Font = new Font("Segoe UI", 10);
            ResumeLayout(false);
        }
    }
}
