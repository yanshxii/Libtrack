namespace LibTrack;
using System.Reflection;

public class DashboardForm : UserControl
{
    public DashboardForm()
    {
        BackColor = Ui.Pale;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, Padding = new Padding(2) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 105));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 53));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 47));
        Controls.Add(layout);

        var stats = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        stats.Controls.Add(Stat("Total Books", "1,250", "📚"));
        stats.Controls.Add(Stat("Available Copies", "980", "✓"));
        stats.Controls.Add(Stat("Borrowed Copies", "210", "↗"));
        stats.Controls.Add(Stat("Overdue", "12", "!"));
        layout.Controls.Add(stats, 0, 0);
        layout.SetColumnSpan(stats, 2);

        var quick = new GroupBox { Text = "Quick Actions", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10, FontStyle.Bold), Padding = new Padding(12) };
        var quickGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
        quickGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); quickGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        quickGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50)); quickGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        foreach (var name in new[] { "＋ Add Book" })
        {
            var b = Ui.Button(name, true); b.Dock = DockStyle.Fill; b.Click += (_, _) => AddBook(); quickGrid.Controls.Add(b);
        }
        foreach (var name in new[] { "＋ Register Borrower" })
        {
            var b = Ui.Button(name, true); b.Dock = DockStyle.Fill; b.Click += (_, _) => RegisterBorrower(); quickGrid.Controls.Add(b);
        }
        foreach (var name in new[] { "↔ Borrow Book" })
        {
            var b = Ui.Button(name, true); b.Dock = DockStyle.Fill; b.Click += (_, _) => ConfirmBorrowing(); quickGrid.Controls.Add(b);
        }
        foreach (var name in new[] { "↩ Return Book" })
        {
            var b = Ui.Button(name, true); b.Dock = DockStyle.Fill; b.Click += (_, _) => BorrowBook(); quickGrid.Controls.Add(b);
        }
        quick.Controls.Add(quickGrid);
        layout.Controls.Add(quick, 0, 1);

        var activity = new GroupBox { Text = "Recent Activities", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10, FontStyle.Bold), Padding = new Padding(10) };
        var grid = Ui.Grid(); Ui.AddColumns(grid, "Date & Time", "Activity", "Details");
        grid.Rows.Add("Today 09:45", "Book Returned", "The Great Gatsby");
        grid.Rows.Add("Today 09:20", "Book Borrowed", "1984");
        grid.Rows.Add("Yesterday", "Sale Recorded", "₱250.00");
        grid.Rows.Add("Yesterday", "Payment Received", "₱150.00");
        activity.Controls.Add(grid); layout.Controls.Add(activity, 1, 1);

        var overview = new GroupBox { Text = "Library Overview", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10, FontStyle.Bold), Padding = new Padding(12) };
        var note = Ui.Label("Inventory summary" + Environment.NewLine + "" + Environment.NewLine + "Fiction                 420 copies" + Environment.NewLine + "Non-fiction          310 copies" + Environment.NewLine + "Science                180 copies" + Environment.NewLine + "History                 140 copies" + Environment.NewLine + "Others                  200 copies", 11);
        overview.Controls.Add(note); layout.Controls.Add(overview, 0, 2);

        var overdue = new GroupBox { Text = "Overdue Books", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10, FontStyle.Bold), Padding = new Padding(10) };
        var overdueGrid = Ui.Grid(); Ui.AddColumns(overdueGrid, "Title", "Borrower", "Due Date", "Days Late");
        overdueGrid.Rows.Add("1984", "Juan Dela Cruz", "Dec 18, 2026", "3");
        overdueGrid.Rows.Add("The Hobbit", "Ana Reyes", "Dec 19, 2026", "2");
        overdue.Controls.Add(overdueGrid); layout.Controls.Add(overdue, 1, 2);
    }
    private void AddBook()
    {
        BooksForm instance = new BooksForm();
        MethodInfo? method = typeof(BooksForm).GetMethod("AddBook", BindingFlags.NonPublic | BindingFlags.Instance);
        method?.Invoke(instance, null);
    }
    private void RegisterBorrower()
    {
        BorrowersForm instance = new BorrowersForm();
        MethodInfo? method = typeof(BorrowersForm).GetMethod("RegisterBorrower", BindingFlags.NonPublic | BindingFlags.Instance);
        method?.Invoke(instance, null);
    }
    private void ConfirmBorrowing()
    {
        BorrowersForm instance = new BorrowersForm();
        MethodInfo? method = typeof(BorrowersForm).GetMethod("ConfirmBorrowing", BindingFlags.NonPublic | BindingFlags.Instance);
        method?.Invoke(instance, null);
    }
    private void BorrowBook()
    {
        MainForm instance = new MainForm();
        MethodInfo? method = typeof(MainForm).GetMethod("ShowPage", BindingFlags.NonPublic | BindingFlags.Instance);
        method?.Invoke(instance, new object[] { "Borrowing" });
    }
    private Control Stat(string title, string value, string symbol)
    {
        var p = new Panel { Width = 205, Height = 82, BackColor = Color.White, Margin = new Padding(5), Padding = new Padding(10) };
        p.Controls.Add(new Label { Text = symbol, Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = Ui.Blue, Location = new Point(8, 19), AutoSize = true });
        p.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI", 9), ForeColor = Ui.Muted, Location = new Point(55, 12), AutoSize = true });
        p.Controls.Add(new Label { Text = value, Font = new Font("Segoe UI", 19, FontStyle.Bold), ForeColor = Ui.Navy, Location = new Point(55, 35), AutoSize = true });
        return p;
    }
}
