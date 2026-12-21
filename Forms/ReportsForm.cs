namespace LibTrack;

public class ReportsForm : UserControl
{
    public ReportsForm()
    {
        BackColor = Ui.Pale; Ui.PageHeader(this, "Reports", "Review library inventory, borrowing activity and revenue.");
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(4, 78, 4, 4) }; Controls.Add(body);
        var filters = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 55 };
        filters.Controls.Add(Ui.Label("From"));
        filters.Controls.Add(new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 120 });
        filters.Controls.Add(Ui.Label("To"));
        filters.Controls.Add(new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 120 });
        var type = new ComboBox { Width = 155, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(4, 7, 4, 4) };
        type.Items.AddRange(new object[] { "All reports", "Inventory", "Borrowing", "Sales", "Revenue" }); type.SelectedIndex = 0; filters.Controls.Add(type);
        var generate = Ui.Button("Generate Report", true); generate.Click += (_, _) => Ui.ShowNotConnected("Generate Report"); filters.Controls.Add(generate);
        var export = Ui.Button("Export"); export.Click += (_, _) => Ui.ShowNotConnected("Export Report"); filters.Controls.Add(export);
        body.Controls.Add(filters);
        var summary = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 100 };
        summary.Controls.Add(Metric("Borrowing fees", "₱2,450.00"));
        summary.Controls.Add(Metric("Book sales", "₱8,750.00"));
        summary.Controls.Add(Metric("Total revenue", "₱11,200.00"));
        body.Controls.Add(summary);
        var grid = Ui.Grid(); Ui.AddColumns(grid, "Report Item", "Count / Amount", "Notes");
        grid.Rows.Add("Total book titles", "420", "Distinct titles in catalog");
        grid.Rows.Add("Physical copies", "1,250", "All copy statuses");
        grid.Rows.Add("Available copies", "980", "Ready to borrow or sell");
        grid.Rows.Add("Active borrowings", "210", "Currently not returned");
        grid.Rows.Add("Overdue borrowings", "12", "Past due date");
        body.Controls.Add(grid); grid.BringToFront();
    }

    private Control Metric(string label, string value)
    {
        var p = new Panel { Width = 220, Height = 76, BackColor = Color.White, Margin = new Padding(6), Padding = new Padding(10) };
        p.Controls.Add(new Label { Text = label, ForeColor = Ui.Muted, AutoSize = true, Location = new Point(10, 8) });
        p.Controls.Add(new Label { Text = value, ForeColor = Ui.Navy, Font = new Font("Segoe UI", 17, FontStyle.Bold), AutoSize = true, Location = new Point(10, 32) });
        return p;
    }
}
