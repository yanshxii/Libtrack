
using LibraryManagementApp;
using System;
using System.Linq;
using System.Windows.Forms;

namespace LibTrack;

public class BorrowingForm : UserControl
{
    private readonly BorrowingService borrowingService = new BorrowingService();

    private ComboBox borrowerCombo = new ComboBox();
    private ComboBox copyCombo = new ComboBox();
    private DateTimePicker dueDatePicker = new DateTimePicker();
    private NumericUpDown feeInput = new NumericUpDown();

    private DataGridView grid = new DataGridView();

    public BorrowingForm()
    {
        BackColor = Ui.Pale;

        Ui.PageHeader(
            this,
            "Borrowing && Returns",
            "Issue available copies, set due dates and process returns.");

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(4, 78, 4, 4)
        };

        Controls.Add(body);

        // New borrowing form
        var form = new GroupBox
        {
            Text = "New Borrowing",
            Dock = DockStyle.Top,
            Height = 165,
            Padding = new Padding(12),
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 2
        };

        for (int i = 0; i < 4; i++)
        {
            fields.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25));
        }

        // Borrower ComboBox
        borrowerCombo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 190
        };

        AddField(fields, "Borrower", borrowerCombo, 0, 0);

        // Available copy ComboBox
        copyCombo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 190
        };

        AddField(fields, "Book copy", copyCombo, 1, 0);

        // Due date
        dueDatePicker = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Width = 190,
            Value = DateTime.Today.AddDays(14),
            MinDate = DateTime.Today
        };

        AddField(fields, "Due date", dueDatePicker, 2, 0);

        // Borrowing fee
        feeInput = new NumericUpDown
        {
            Width = 190,
            Minimum = 0,
            Maximum = 100000,
            DecimalPlaces = 2,
            ThousandsSeparator = true
        };

        AddField(fields, "Borrowing fee (₱)", feeInput, 3, 0);

        // Confirm Borrowing button
        var issue = Ui.Button("Confirm Borrowing", true);
        issue.Click += (_, _) => ConfirmBorrowing();

        fields.Controls.Add(issue, 3, 1);

        form.Controls.Add(fields);
        body.Controls.Add(form);

        // Search and return toolbar
        var bar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            Padding = new Padding(0, 7, 0, 0)
        };

        bar.Controls.Add(
            Ui.SearchBox("Search transaction or borrower..."));

        var ret = Ui.Button("Process Return", true);
        ret.Click += (_, _) => ProcessReturn();

        bar.Controls.Add(ret);
        body.Controls.Add(bar);

        // Borrowing records grid
        grid = Ui.Grid();

        Ui.AddColumns(
            grid,
            "Transaction ID",
            "Borrower",
            "Book Copy",
            "Borrowed Date",
            "Due Date",
            "Status",
            "Fee");

        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.ReadOnly = true;

        body.Controls.Add(grid);
        grid.BringToFront();

        // Load database information
        LoadBorrowers();
        LoadAvailableCopies();
        LoadBorrowings();
    }

    // Load borrowers from database
    private void LoadBorrowers()
    {
        try
        {
            var borrowers = borrowingService.GetBorrowers();

            borrowerCombo.DataSource = null;
            borrowerCombo.DataSource = borrowers;
            borrowerCombo.DisplayMember = "FullName";
            borrowerCombo.ValueMember = "BorrowerID";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Unable to load borrowers: " + ex.Message);
        }
    }

    // Load available book copies
    private void LoadAvailableCopies()
    {
        try
        {
            var copies = borrowingService.GetAvailableCopies();

            copyCombo.DataSource = null;
            copyCombo.DataSource = copies;
            copyCombo.DisplayMember = "DisplayText";
            copyCombo.ValueMember = "CopyID";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Unable to load available book copies: " + ex.Message);
        }
    }

    // Confirm a new borrowing
    private void ConfirmBorrowing()
    {
        try
        {
            if (borrowerCombo.SelectedItem is not BorrowerOption selectedBorrower)
            {
                MessageBox.Show("Please select a borrower.");
                return;
            }

            if (copyCombo.SelectedItem is not BorrowableCopyOption selectedCopy)
            {
                MessageBox.Show("Please select an available book copy.");
                return;
            }

            DateOnly borrowingDate =
                DateOnly.FromDateTime(DateTime.Today);

            DateOnly dueDate =
                DateOnly.FromDateTime(dueDatePicker.Value);

            if (dueDate < borrowingDate)
            {
                MessageBox.Show("Due date cannot be earlier than today.");
                return;
            }

            decimal fee = feeInput.Value;

            BorrowTransaction borrowing = new BorrowTransaction(
                0,
                borrowingDate,
                fee,
                selectedBorrower.BorrowerID,
                dueDate,
                null,
                fee,
                BorrowTransaction.BorrowingStatus.Active
            );

            borrowing.CreateBorrowing();

            borrowingService.CreateBorrowing(
                borrowing,
                selectedCopy.CopyID);

            MessageBox.Show("Borrowing recorded successfully!");

            // Refresh the form
            LoadAvailableCopies();
            LoadBorrowings();

            feeInput.Value = 0;
            dueDatePicker.Value = DateTime.Today.AddDays(14);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Unable to record borrowing: " + ex.Message);
        }
    }

    // Process return for selected borrowing
    private void ProcessReturn()
    {
        try
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a borrowing record from the table.");

                return;
            }

            int transactionID = Convert.ToInt32(
                grid.SelectedRows[0].Cells[0].Value);

            string status =
                grid.SelectedRows[0].Cells[5].Value?.ToString() ?? "";

            if (status == "Returned")
            {
                MessageBox.Show("This book has already been returned.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to process this return?",
                "Confirm Return",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            borrowingService.ProcessReturn(transactionID);

            MessageBox.Show("Book returned successfully!");

            // Refresh available copies and borrowing records
            LoadAvailableCopies();
            LoadBorrowings();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Unable to process return: " + ex.Message);
        }
    }

    // Load borrowing records into DataGridView
    private void LoadBorrowings()
    {
        try
        {
            grid.Rows.Clear();

            var borrowings = borrowingService.GetAllBorrowings();

            foreach (var borrowing in borrowings)
            {
                grid.Rows.Add(
                    borrowing.TransactionID,
                    borrowing.BorrowerName,
                    $"{borrowing.BookTitle} - Copy #{borrowing.CopyID}",
                    borrowing.BorrowedDate.ToString("MMM dd, yyyy"),
                    borrowing.DueDate.ToString("MMM dd, yyyy"),
                    borrowing.Status,
                    borrowing.BorrowingFee == 0
                        ? "Free"
                        : $"₱{borrowing.BorrowingFee:N2}"
                );
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Unable to load borrowing records: " + ex.Message);
        }
    }

    // Reusable field layout
    private void AddField(
        TableLayoutPanel panel,
        string label,
        Control input,
        int column,
        int row)
    {
        var cell = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false
        };

        cell.Controls.Add(Ui.Label(label));

        input.Width = 190;

        cell.Controls.Add(input);

        panel.Controls.Add(cell, column, row);
    }
}
