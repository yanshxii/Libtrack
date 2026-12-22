namespace LibTrack;

public class MainForm : Form
{
    private readonly Panel contentPanel = new();
    private readonly Label pageTitle = new();
    private readonly Dictionary<string, UserControl> pages = new();

    public MainForm()
    {
        Text = "Library Management System";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1100, 700);
        Size = new Size(1450, 900);
        BackColor = Ui.Pale;
        Font = new Font("Segoe UI", 9);

        var shell = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 235));
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(shell);

        var sidebar = new Panel { Dock = DockStyle.Fill, BackColor = Ui.Navy, Padding = new Padding(12) };
        shell.Controls.Add(sidebar, 0, 0);

        var brand = new Label { Text = "📚" + Environment.NewLine + "LIBRARY" + Environment.NewLine + "MANAGEMENT" + Environment.NewLine + "SYSTEM", Dock = DockStyle.Top, Height = 170, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.White, Font = new Font("Segoe UI", 17, FontStyle.Bold) };
        sidebar.Controls.Add(brand);

        var nav = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(0, 8, 0, 0) };
        sidebar.Controls.Add(nav);
        nav.BringToFront();
        brand.BringToFront();

        AddNav(nav, "Dashboard", () => ShowPage("Dashboard"));
        AddNav(nav, "Dashboard", () => ShowPage("Dashboard"));
        AddNav(nav, "Dashboard", () => ShowPage("Dashboard"));
        AddNav(nav, "Dashboard", () => ShowPage("Dashboard"));
        AddNav(nav, "Books", () => ShowPage("Books"));
        AddNav(nav, "Borrowers", () => ShowPage("Borrowers"));
        AddNav(nav, "Borrowing & Returns", () => ShowPage("Borrowing"));
        AddNav(nav, "Book Sales", () => ShowPage("Sales"));
        AddNav(nav, "Payments", () => ShowPage("Payments"));
        AddNav(nav, "Employees", () => ShowPage("Employees"));
        AddNav(nav, "Attendance", () => ShowPage("Attendance"));
        AddNav(nav, "Reports", () => ShowPage("Reports"));

        var right = new Panel { Dock = DockStyle.Fill, BackColor = Ui.Pale, Padding = new Padding(18) };
        shell.Controls.Add(right, 1, 0);
        var top = new Panel { Dock = DockStyle.Top, Height = 48 };
        pageTitle.Text = "Library Management System";
        pageTitle.Font = new Font("Segoe UI", 15, FontStyle.Bold);
        pageTitle.ForeColor = Ui.Navy;
        pageTitle.AutoSize = true;
        pageTitle.Location = new Point(4, 8);
        top.Controls.Add(pageTitle);
        right.Controls.Add(top);

        contentPanel.Dock = DockStyle.Fill;
        contentPanel.Padding = new Padding(0, 8, 0, 0);
        right.Controls.Add(contentPanel);
        contentPanel.BringToFront();

        pages["Dashboard"] = new DashboardForm(ShowPage);
        pages["Books"] = new BooksForm();
        pages["Borrowers"] = new BorrowersForm();
        pages["Borrowing"] = new BorrowingForm();
        pages["Sales"] = new SalesForm();
        pages["Payments"] = new PaymentsForm();
        pages["Employees"] = new EmployeesForm();
        pages["Attendance"] = new AttendanceForm();
        pages["Reports"] = new ReportsForm();

        ShowPage("Dashboard");
    }

    private void AddNav(FlowLayoutPanel nav, string text, Action action)
    {
        var button = new Button { Text = "   " + text, Width = 205, Height = 43, TextAlign = ContentAlignment.MiddleLeft, FlatStyle = FlatStyle.Flat, BackColor = Ui.Navy, ForeColor = Color.White, Font = new Font("Segoe UI", 10), Margin = new Padding(0, 3, 0, 3), Cursor = Cursors.Hand };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(49, 82, 119);
        button.Click += (_, _) => action();
        nav.Controls.Add(button);
    }

    private void ShowPage(string name)
    {
        contentPanel.Controls.Clear();
        var page = pages[name];
        page.Dock = DockStyle.Fill;
        contentPanel.Controls.Add(page);
        pageTitle.Text = name == "Borrowing" ? "Borrowing & Returns" : name == "Sales" ? "Book Sales" : name;
    }
}
