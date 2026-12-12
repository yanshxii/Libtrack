
using System.Drawing.Drawing2D;
using System.Data;
using System.Drawing;
using Microsoft.Data.Sqlite;

namespace LibTrack;

public class MainForm : Form
{
    private readonly Panel sidebar = new();
    private readonly Panel content = new();
    private DataGridView grid = new();
    private readonly Label heading = new();
    private readonly TextBox searchBox = new();

    private string currentPage = "Dashboard";
    private PageInfo? selectedPage;

    private record FieldInfo(string Name, string Label, bool Required = false);

    private record PageInfo(
        string Title,
        string Table,
        string IdColumn,
        string Query,
        FieldInfo[] Fields
    );

    private readonly Dictionary<string, PageInfo> pages = new()
    {
        ["Books"] = new(
            "Books", "Books", "BookID",
            @"SELECT b.BookID AS ID, b.Title, b.Author,
              c.CategoryName AS Category, b.CategoryID, b.Description
              FROM Books b LEFT JOIN Categories c
              ON b.CategoryID = c.CategoryID",
            new[]
            {
                new FieldInfo("Title","Title",true),
                new FieldInfo("Author","Author",true),
                new FieldInfo("CategoryID","Category ID"),
                new FieldInfo("Description","Description")
            }),

        ["Book Copies"] = new(
            "Book Copies", "BookCopies", "CopyID",
            @"SELECT CopyID AS ID, BookID, Status, AcquisitionDate
              FROM BookCopies",
            new[]
            {
                new FieldInfo("BookID","Book ID",true),
                new FieldInfo("Status","Status",true),
                new FieldInfo("AcquisitionDate","Acquisition Date")
            }),

        ["Categories"] = new(
            "Categories", "Categories", "CategoryID",
            "SELECT CategoryID AS ID, CategoryName, Description FROM Categories",
            new[]
            {
                new FieldInfo("CategoryName","Category Name",true),
                new FieldInfo("Description","Description")
            }),

        ["Borrowers"] = new(
            "Borrowers", "Borrowers", "BorrowerID",
            "SELECT BorrowerID AS ID, FullName, ContactNumber, Address FROM Borrowers",
            new[]
            {
                new FieldInfo("FullName","Full Name",true),
                new FieldInfo("ContactNumber","Contact Number"),
                new FieldInfo("Address","Address")
            }),

        ["Transactions"] = new(
            "Transactions", "Transactions", "TransactionID",
            "SELECT TransactionID AS ID, TransactionType, TransactionDate, TotalAmount FROM Transactions",
            new[]
            {
                new FieldInfo("TransactionType","Transaction Type",true),
                new FieldInfo("TransactionDate","Transaction Date",true),
                new FieldInfo("TotalAmount","Total Amount",true)
            }),

        ["Borrow Transactions"] = new(
            "Borrow Transactions", "BorrowTransactions", "BorrowTransactionID",
            @"SELECT BorrowTransactionID AS ID, TransactionID, BorrowerID,
              BookCopyID, BorrowingDate, DueDate, ReturnDate, BorrowingFee, Status
              FROM BorrowTransactions",
            new[]
            {
                new FieldInfo("TransactionID","Transaction ID",true),
                new FieldInfo("BorrowerID","Borrower ID",true),
                new FieldInfo("BookCopyID","Book Copy ID",true),
                new FieldInfo("BorrowingDate","Borrowing Date",true),
                new FieldInfo("DueDate","Due Date",true),
                new FieldInfo("ReturnDate","Return Date"),
                new FieldInfo("BorrowingFee","Borrowing Fee",true),
                new FieldInfo("Status","Status",true)
            }),

        ["Sales Transactions"] = new(
            "Sales Transactions", "SalesTransactions", "SalesTransactionID",
            @"SELECT SalesTransactionID AS ID, TransactionID,
              CustomerName, SaleDate FROM SalesTransactions",
            new[]
            {
                new FieldInfo("TransactionID","Transaction ID",true),
                new FieldInfo("CustomerName","Customer Name",true),
                new FieldInfo("SaleDate","Sale Date",true)
            }),

        ["Employees"] = new(
            "Employees", "Employees", "EmployeeID",
            "SELECT EmployeeID AS ID, FullName, Position, ContactNumber FROM Employees",
            new[]
            {
                new FieldInfo("FullName","Full Name",true),
                new FieldInfo("Position","Position"),
                new FieldInfo("ContactNumber","Contact Number")
            }),

        ["Attendance"] = new(
            "Attendance", "AttendanceRecords", "AttendanceID",
            "SELECT AttendanceID AS ID, EmployeeID, Date, TimeIn, TimeOut FROM AttendanceRecords",
            new[]
            {
                new FieldInfo("EmployeeID","Employee ID",true),
                new FieldInfo("Date","Date",true),
                new FieldInfo("TimeIn","Time In"),
                new FieldInfo("TimeOut","Time Out")
            }),

        ["Payments"] = new(
            "Payments", "Payments", "PaymentID",
            "SELECT PaymentID AS ID, TransactionID, Amount, PaymentDate, PaymentMethod FROM Payments",
            new[]
            {
                new FieldInfo("TransactionID","Transaction ID",true),
                new FieldInfo("Amount","Amount",true),
                new FieldInfo("PaymentDate","Payment Date",true),
                new FieldInfo("PaymentMethod","Payment Method",true)
            })
    };

   public MainForm()
{
    Text = "LibTrack - Library Management System";

    Size = new Size(1250, 800);
    MinimumSize = new Size(1000, 650);

    StartPosition = FormStartPosition.CenterScreen;

    BackColor = Color.FromArgb(245, 247, 250);

    Font = new Font("Segoe UI", 9.5f);

    BuildSidebar();
    BuildContent();

    ShowDashboard();
}

private void BuildSidebar()
{
    sidebar.Dock = DockStyle.None;
    sidebar.Location = new Point(0, 0);
    sidebar.Size = new Size(215, ClientSize.Height);
    sidebar.Anchor = AnchorStyles.Top |
                     AnchorStyles.Bottom |
                     AnchorStyles.Left;

    sidebar.BackColor = Color.FromArgb(255, 107, 32);

    Controls.Add(sidebar);

    Panel logoPanel = new Panel
    {
        Location = new Point(0, 0),
        Size = new Size(215, 85),
        BackColor = Color.White
    };

    Label logo = new Label
    {
        Text = "LIBTRACK",
        ForeColor = Color.Black,
        Font = new Font("Segoe UI", 21, FontStyle.Bold),
        Location = new Point(15, 8),
        AutoSize = true
    };

    Label logoSubtitle = new Label
    {
        Text = "Library Management System",
        ForeColor = Color.FromArgb(70, 70, 70),
        Font = new Font("Segoe UI", 8.5f),
        Location = new Point(17, 48),
        AutoSize = true
    };

    logoPanel.Controls.Add(logo);
    logoPanel.Controls.Add(logoSubtitle);
    sidebar.Controls.Add(logoPanel);

    Label menuTitle = new Label
    {
        Text = "Library Menu",
        ForeColor = Color.FromArgb(90, 45, 15),
        Font = new Font("Segoe UI", 11),
        Location = new Point(15, 100),
        AutoSize = true
    };

    sidebar.Controls.Add(menuTitle);

    string[] menus =
    {
        "Dashboard",
        "Books",
        "Book Copies",
        "Categories",
        "Borrowers",
        "Transactions",
        "Borrow Transactions",
        "Sales Transactions",
        "Employees",
        "Attendance",
        "Payments"
    };

    int y = 135;

    foreach (string menu in menus)
    {
        Button btn = new Button
        {
            Text = menu,
            Location = new Point(10, y),
            Size = new Size(195, 38),
            ForeColor = Color.Black,
            BackColor = Color.FromArgb(255, 107, 32),
            Font = new Font("Segoe UI", 9.5f),
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand
        };

        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor =
            Color.FromArgb(255, 145, 70);

        btn.Click += (s, e) => Navigate(menu);

        sidebar.Controls.Add(btn);

        y += 42;
    }
}
   private void Navigate(string menu)
{
    currentPage = menu;

    if (menu == "Dashboard")
    {
        ShowDashboard();
        return;
    }

    if (pages.TryGetValue(menu, out PageInfo? page))
    {
        ShowDataPage(page);
    }
}

  private void BuildContent()
{
    content.Dock = DockStyle.None;

    content.Location = new Point(215, 0);

    content.Size = new Size(
        ClientSize.Width - 215,
        ClientSize.Height
    );

    content.Anchor =
        AnchorStyles.Top |
        AnchorStyles.Bottom |
        AnchorStyles.Left |
        AnchorStyles.Right;

    content.Padding = new Padding(25);

    content.Paint += (s, e) =>
    {
        using LinearGradientBrush brush =
            new LinearGradientBrush(
                content.ClientRectangle,
                Color.FromArgb(255, 205, 95),
                Color.FromArgb(255, 145, 75),
                LinearGradientMode.Horizontal
            );

        e.Graphics.FillRectangle(
            brush,
            content.ClientRectangle
        );
    };

    Controls.Add(content);

    sidebar.BringToFront();
}
   private void PreparePage(string title, string subtitle)
{
    content.Controls.Clear();

    heading.Text = title;
    heading.Location = new Point(25, 20);
    heading.AutoSize = true;
    heading.Font = new Font("Segoe UI", 22, FontStyle.Bold);
    heading.ForeColor = Color.Black;

    content.Controls.Add(heading);

    Label description = new Label
    {
        Text = subtitle,
        Location = new Point(30, 65),
        AutoSize = true,
        Font = new Font("Segoe UI", 10),
        ForeColor = Color.Black
    };

    content.Controls.Add(description);

    // Decorative dotted line
    Label line = new Label
    {
        Text = "................................................................................................................➜",
        Location = new Point(30, 85),
        AutoSize = true,
        Font = new Font("Segoe UI", 10),
        ForeColor = Color.Black
    };

    content.Controls.Add(line);
}

    private int GetCount(string table)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = $"SELECT COUNT(*) FROM {table}";

        return Convert.ToInt32(command.ExecuteScalar());
    }

    private void ShowDashboard()
{
    PreparePage(
        "Welcome to LibTrack!",
        "Your Library Management System"
    );

    string[] tables =
    {
        "Books",
        "BookCopies",
        "Borrowers",
        "Employees"
    };

    string[] captions =
    {
        "Books",
        "Book Copies",
        "Borrowers",
        "Employees"
    };

    // Card positions: three on top, one below
    Point[] positions =
    {
        new Point(25, 125),
        new Point(190, 125),
        new Point(355, 125),
        new Point(25, 285)
    };

    for (int i = 0; i < tables.Length; i++)
    {
        Panel card = new Panel
        {
            Location = positions[i],
            Size = new Size(145, 145),
            BackColor = Color.White
        };

        // Card title
        Label title = new Label
        {
            Text = captions[i],
            Location = new Point(15, 15),
            AutoSize = true,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Color.Black
        };

        // Record count
        Label number = new Label
        {
            Text = GetCount(tables[i]).ToString(),
            Location = new Point(15, 60),
            Size = new Size(115, 55),
            Font = new Font("Segoe UI", 30, FontStyle.Bold),
            ForeColor = Color.FromArgb(255, 107, 32),
            TextAlign = ContentAlignment.MiddleCenter
        };

        Label footer = new Label
        {
            Text = "Total Records",
            Location = new Point(15, 115),
            AutoSize = true,
            Font = new Font("Segoe UI", 8),
            ForeColor = Color.Gray
        };

        card.Controls.Add(title);
        card.Controls.Add(number);
        card.Controls.Add(footer);

        content.Controls.Add(card);
    }
}
    private void ShowDataPage(PageInfo page)
    {
        selectedPage = page;

        PreparePage(
            page.Title,
            "Manage, add, edit, delete, and search records."
        );

        Panel toolbar = new Panel
        {
            Location = new Point(25, 105),
            Size = new Size(950, 50),
            Anchor = AnchorStyles.Top | AnchorStyles.Left |
                     AnchorStyles.Right
        };

        content.Controls.Add(toolbar);

        searchBox.Clear();
        searchBox.PlaceholderText = "Search records...";
        searchBox.Location = new Point(0, 8);
        searchBox.Size = new Size(220, 32);

        toolbar.Controls.Add(searchBox);

        AddButton(toolbar, "Search", 230,
            (s, e) => LoadGrid(page, searchBox.Text));

        AddButton(toolbar, "Refresh", 330,
            (s, e) =>
            {
                searchBox.Clear();
                LoadGrid(page);
            });

        AddButton(toolbar, "+ Add New", 430,
            (s, e) => AddRecord(page));

        AddButton(toolbar, "Edit Selected", 545,
            (s, e) => EditRecord(page));

        AddButton(toolbar, "Delete Selected", 680,
            (s, e) => DeleteRecord(page));

        grid = new DataGridView
        {
            Location = new Point(25, 165),
            Size = new Size(950, 480),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                     AnchorStyles.Left | AnchorStyles.Right,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false
        };

        content.Controls.Add(grid);

        LoadGrid(page);
    }
private void AddButton(
    Panel panel,
    string text,
    int x,
    EventHandler action)
{
    Button button = new Button
    {
        Text = text,
        Location = new Point(x, 7),
        Size = new Size(120, 34),
        BackColor = Color.FromArgb(255, 107, 32),
        ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat,
        Font = new Font("Segoe UI", 9),
        Cursor = Cursors.Hand
    };

    button.FlatAppearance.BorderSize = 0;
    button.FlatAppearance.MouseOverBackColor =
        Color.FromArgb(230, 85, 20);

    button.Click += action;

    panel.Controls.Add(button);
}
    

    private void LoadGrid(PageInfo page, string search = "")
    {
        try
        {
            using var connection = Database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = page.Query;

            DataTable table = new DataTable();

            using var reader = command.ExecuteReader();
            table.Load(reader);

            if (!string.IsNullOrWhiteSpace(search))
            {
                string safe = search.Replace("'", "''");

                var filters = table.Columns
                    .Cast<DataColumn>()
                    .Where(c => c.ColumnName != "ID")
                    .Select(c =>
                        $"CONVERT([{c.ColumnName}], 'System.String') LIKE '%{safe}%'");

                string filter = string.Join(" OR ", filters);

                if (!string.IsNullOrWhiteSpace(filter))
                {
                    table.DefaultView.RowFilter = filter;
                    grid.DataSource = table.DefaultView;
                }
                else
                {
                    grid.DataSource = table;
                }
            }
            else
            {
                grid.DataSource = table;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Loading Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void AddRecord(PageInfo page)
    {
        ShowRecordDialog(page, null);
    }

    private void EditRecord(PageInfo page)
    {
        if (grid.CurrentRow == null)
        {
            MessageBox.Show("Please select a record first.");
            return;
        }

        int id = Convert.ToInt32(
            grid.CurrentRow.Cells["ID"].Value
        );

        ShowRecordDialog(page, id);
    }

    private void DeleteRecord(PageInfo page)
    {
        if (grid.CurrentRow == null)
        {
            MessageBox.Show("Please select a record first.");
            return;
        }

        int id = Convert.ToInt32(
            grid.CurrentRow.Cells["ID"].Value
        );

        DialogResult result = MessageBox.Show(
            "Are you sure you want to delete this record?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        );

        if (result != DialogResult.Yes)
            return;

        try
        {
            using var connection = Database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText =
                $"DELETE FROM {page.Table} WHERE {page.IdColumn} = @id";

            command.Parameters.AddWithValue("@id", id);

            command.ExecuteNonQuery();

            LoadGrid(page);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Unable to delete this record. It may be connected to another record.\\n\\n" +
                ex.Message,
                "Delete Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void ShowRecordDialog(PageInfo page, int? id)
    {
        using Form dialog = new Form
        {
            Text = id.HasValue ? "Edit " + page.Title : "Add " + page.Title,
            Size = new Size(520, Math.Min(800, 170 + page.Fields.Length * 65)),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            BackColor = Color.FromArgb(248, 250, 252)
        };

        Dictionary<string, TextBox> inputs = new();

        Dictionary<string, object?> existing = new();

        if (id.HasValue)
        {
            using var connection = Database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText =
                $"SELECT * FROM {page.Table} WHERE {page.IdColumn} = @id";

            command.Parameters.AddWithValue("@id", id.Value);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    existing[reader.GetName(i)] =
                        reader.IsDBNull(i) ? "" : reader.GetValue(i);
                }
            }
        }

        int y = 20;

        foreach (FieldInfo field in page.Fields)
        {
            Label label = new Label
            {
                Text = field.Label + (field.Required ? " *" : ""),
                Location = new Point(22, y),
                AutoSize = true
            };

            TextBox input = new TextBox
            {
                Location = new Point(22, y + 22),
                Size = new Size(455, 28),
                Text = existing.TryGetValue(field.Name, out var value)
                    ? Convert.ToString(value) ?? ""
                    : ""
            };

            dialog.Controls.Add(label);
            dialog.Controls.Add(input);

            inputs[field.Name] = input;

            y += 60;
        }

        Button save = new Button
        {
            Text = "Save",
            Location = new Point(270, y + 5),
            Size = new Size(95, 35),
            BackColor = Color.FromArgb(38, 89, 140),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        Button cancel = new Button
        {
            Text = "Cancel",
            Location = new Point(375, y + 5),
            Size = new Size(95, 35),
            DialogResult = DialogResult.Cancel
        };

        save.FlatAppearance.BorderSize = 0;

        save.Click += (s, e) =>
        {
            foreach (FieldInfo field in page.Fields)
            {
                if (field.Required &&
                    string.IsNullOrWhiteSpace(inputs[field.Name].Text))
                {
                    MessageBox.Show(field.Label + " is required.");
                    inputs[field.Name].Focus();
                    return;
                }
            }

            try
            {
                using var connection = Database.GetConnection();
                using var command = connection.CreateCommand();

                string columns = string.Join(
                    ",",
                    page.Fields.Select(f => f.Name)
                );

                if (id.HasValue)
                {
                    string updates = string.Join(
                        ",",
                        page.Fields.Select(
                            (f, i) => $"{f.Name} = @p{i}"
                        )
                    );

                    command.CommandText =
                        $"UPDATE {page.Table} SET {updates} " +
                        $"WHERE {page.IdColumn} = @id";

                    command.Parameters.AddWithValue("@id", id.Value);
                }
                else
                {
                    string parameters = string.Join(
                        ",",
                        page.Fields.Select((f, i) => "@p" + i)
                    );

                    command.CommandText =
                        $"INSERT INTO {page.Table} ({columns}) " +
                        $"VALUES ({parameters})";
                }

                for (int i = 0; i < page.Fields.Length; i++)
                {
                    FieldInfo field = page.Fields[i];

                    string input = inputs[field.Name].Text.Trim();

                    object value = input;

                    if (string.IsNullOrWhiteSpace(input))
                    {
                        value = DBNull.Value;
                    }
                    else if (
                        field.Name.EndsWith("ID") ||
                        field.Name == "Amount" ||
                        field.Name == "TotalAmount" ||
                        field.Name == "BorrowingFee"
                    )
                    {
                        if (!decimal.TryParse(input, out decimal number))
                        {
                            MessageBox.Show(
                                field.Label + " must be a valid number."
                            );
                            return;
                        }

                        value = number;
                    }

                    command.Parameters.AddWithValue("@p" + i, value);
                }

                command.ExecuteNonQuery();

                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save record. Check your entries and related IDs.\\n\\n" +
                    ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        };

        dialog.Controls.Add(save);
        dialog.Controls.Add(cancel);

        dialog.AcceptButton = save;
        dialog.CancelButton = cancel;

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            LoadGrid(page);
        }
    }
}
