namespace LibTrack;

public class BorrowingForm : UserControl
{
    public BorrowingForm()
    {
        BackColor = Ui.Pale; Ui.PageHeader(this, "Borrowing & Returns", "Issue available copies, set due dates and process returns.");
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(4, 78, 4, 4) }; Controls.Add(body);
        var form = new GroupBox { Text = "New Borrowing", Dock = DockStyle.Top, Height = 165, Padding = new Padding(12), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
        var fields = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 2 };
        for (int i = 0; i < 4; i++) fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        AddField(fields, "Borrower", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Items = { "Select borrower", "Juan Dela Cruz", "Maria Santos" } }, 0, 0);
        AddField(fields, "Book copy", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Items = { "Select available copy", "1984 - Copy 02", "The Hobbit - Copy 03" } }, 1, 0);
        AddField(fields, "Due date", new DateTimePicker { Format = DateTimePickerFormat.Short }, 2, 0);
        AddField(fields, "Borrowing fee (₱)", new NumericUpDown { Maximum = 100000, DecimalPlaces = 2 }, 3, 0);
        var issue = Ui.Button("Confirm Borrowing", true); issue.Click += (_, _) => Ui.ShowNotConnected("Confirm Borrowing"); fields.Controls.Add(issue, 3, 1);
        form.Controls.Add(fields); body.Controls.Add(form);
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(0, 7, 0, 0) };
        bar.Controls.Add(Ui.SearchBox("Search transaction or borrower..."));
        var ret = Ui.Button("Process Return", true); ret.Click += (_, _) => Ui.ShowNotConnected("Process Return"); bar.Controls.Add(ret);
        body.Controls.Add(bar);
        var grid = Ui.Grid(); Ui.AddColumns(grid, "Transaction ID", "Borrower", "Book Copy", "Borrowed Date", "Due Date", "Status", "Fee");
        grid.Rows.Add("T001", "Juan Dela Cruz", "1984 - Copy 02", "Dec 10, 2026", "Dec 24, 2026", "Active", "₱20.00");
        grid.Rows.Add("T002", "Maria Santos", "The Hobbit - Copy 03", "Dec 12, 2026", "Dec 19, 2026", "Overdue", "Free");
        body.Controls.Add(grid); grid.BringToFront();
    }

    private void AddField(TableLayoutPanel panel, string label, Control input, int column, int row)
    {
        var cell = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        cell.Controls.Add(Ui.Label(label)); input.Width = 190; cell.Controls.Add(input); panel.Controls.Add(cell, column, row);
    }
}
