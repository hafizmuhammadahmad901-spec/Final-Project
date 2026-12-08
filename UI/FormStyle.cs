namespace BusTicketManagementSystem.UI
{
    public static class FormStyle
    {
        public static void Prepare(Form form, string title)
        {
            form.Text = title;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.Size = new Size(900, 600);
            form.MinimumSize = new Size(760, 500);
            form.BackColor = Color.WhiteSmoke;
            form.Font = new Font("Segoe UI", 10);
        }

        public static void StyleButton(Button button)
        {
            button.BackColor = Color.LightSteelBlue;
            button.ForeColor = Color.Black;
            button.FlatStyle = FlatStyle.Flat;
            button.Height = 38;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
        }
    }
}
