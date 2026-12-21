namespace LibTrack;

internal static class Ui
{
    public static readonly Color Navy = Color.FromArgb(29, 55, 84);
    public static readonly Color Blue = Color.FromArgb(49, 119, 205);
    public static readonly Color Pale = Color.FromArgb(244, 248, 253);
    public static readonly Color Border = Color.FromArgb(218, 228, 241);
    public static readonly Color Ink = Color.FromArgb(35, 52, 72);
    public static readonly Color Muted = Color.FromArgb(105, 122, 142);

    public static Label Label(string text, int size = 10, bool bold = false)
        => new() { Text = text, AutoSize = true, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular), ForeColor = Ink, Margin = new Padding(3, 7, 8, 5) };

    public static Button Button(string text, bool primary = false)
        => new() { Text = text, AutoSize = true, FlatStyle = FlatStyle.Flat, BackColor = primary ? Blue : Color.White, ForeColor = primary ? Color.White : Ink, Font = new Font("Segoe UI", 9, FontStyle.Bold), Padding = new Padding(12, 7, 12, 7), Margin = new Padding(4), Cursor = Cursors.Hand, FlatAppearance = { BorderColor = Border, BorderSize = 1 } };

    public static TextBox SearchBox(string placeholder = "Search...")
        => new() { PlaceholderText = placeholder, Width = 230, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(4, 7, 4, 4) };

    public static DataGridView Grid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            RowHeadersVisible = false,
            EnableHeadersVisualStyles = false,
            Font = new Font("Segoe UI", 9),
            GridColor = Border
        };
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(233, 241, 251), ForeColor = Ink, Font = new Font("Segoe UI", 9, FontStyle.Bold), Padding = new Padding(6) };
        grid.DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.White, ForeColor = Ink, SelectionBackColor = Color.FromArgb(220, 235, 252), SelectionForeColor = Ink, Padding = new Padding(5) };
        grid.RowTemplate.Height = 34;
        return grid;
    }

    public static void AddColumns(DataGridView grid, params string[] columns)
    {
        foreach (var column in columns) grid.Columns.Add(column.Replace(" ", ""), column);
    }

    public static Panel Card(Control content, int padding = 14)
    {
        var panel = new Panel { BackColor = Color.White, Padding = new Padding(padding), Margin = new Padding(7), Dock = DockStyle.Fill };
        panel.Controls.Add(content);
        return panel;
    }

    public static void PageHeader(Control host, string title, string subtitle)
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 76, Padding = new Padding(4, 3, 4, 8) };
        var titleLabel = new Label { Text = title, Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Navy, AutoSize = true, Location = new Point(4, 2) };
        var subLabel = new Label { Text = subtitle, Font = new Font("Segoe UI", 9), ForeColor = Muted, AutoSize = true, Location = new Point(7, 42) };
        header.Controls.Add(titleLabel);
        header.Controls.Add(subLabel);
        host.Controls.Add(header);
        header.BringToFront();
    }

    public static void ShowNotConnected(string action)
        => MessageBox.Show($"{action}\n\nThis is a visual GUI starter. Connect this button to your SQLite service method to enable it.", "Not connected yet", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
