
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementApp;

namespace LibTrack;

public class BorrowersForm : UserControl
{
    private readonly BorrowerService borrowerService = new();
    private readonly DataGridView grid;
    private readonly TextBox searchBox;
    public BorrowersForm()
    {
        BackColor = Ui.Pale;

        Ui.PageHeader(
            this,
            "Borrowers",
            "Register borrowers and review their borrowing history."
        );

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(4, 78, 4, 4)
        };

        Controls.Add(body);

        // TOOLBAR
        var bar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(0, 0, 0, 4)
        };

        searchBox = Ui.SearchBox("Search name or contact...");
        searchBox.TextChanged += (_, _) => LoadBorrowers();
        bar.Controls.Add(searchBox);

        var add = Ui.Button("+ Register Borrower", true);
        add.Click += (_, _) => RegisterBorrower();
        bar.Controls.Add(add);

        var edit = Ui.Button("Edit");
        edit.Click += (_, _) => EditBorrower();
        bar.Controls.Add(edit);

        var history = Ui.Button("Borrowing History");
        history.Click += (_, _) => ViewBorrowingHistory();
        bar.Controls.Add(history);

        // DATA GRID
        grid = Ui.Grid();

        Ui.AddColumns(
            grid,
            "Borrower ID",
            "Full Name",
            "Contact Number",
            "Address",
            "Active Loans"
        );

        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.Dock = DockStyle.Fill;

        // IMPORTANT: Add the grid FIRST, then the toolbar.
        body.Controls.Add(grid);
        body.Controls.Add(bar);

        // Keep toolbar above the grid.
        bar.BringToFront();

        LoadBorrowers();
    }

    // LOAD BORROWERS FROM DATABASE
    private void LoadBorrowers()
    {
        try
        {
            var borrowers = borrowerService.GetAllBorrowers();

            string keyword = searchBox.Text.Trim();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                borrowers = borrowers
                    .Where(b =>
                        b.FullName.Contains(
                            keyword,
                            StringComparison.OrdinalIgnoreCase
                        )
                        ||
                        b.ContactNumber.Contains(
                            keyword,
                            StringComparison.OrdinalIgnoreCase
                        ))
                    .ToList();
            }

            grid.Rows.Clear();

            foreach (var borrower in borrowers)
            {
                grid.Rows.Add(
                    borrower.BorrowerID,
                    borrower.FullName,
                    borrower.ContactNumber,
                    borrower.Address,
                    borrower.ActiveLoans
                );
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Error loading borrowers: " + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    // GET THE SELECTED BORROWER ID
    private int? GetSelectedBorrowerID()
    {
        if (grid.SelectedRows.Count == 0)
        {
            MessageBox.Show(
                "Please select a borrower first.",
                "No Borrower Selected",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            return null;
        }

        return Convert.ToInt32(
            grid.SelectedRows[0].Cells[0].Value
        );
    }

    // REGISTER NEW BORROWER
    private void RegisterBorrower()
    {
        using var form = CreateBorrowerEditor(
            "Register Borrower",
            "",
            "",
            ""
        );

        if (form.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            var borrower = new Borrower(
                0,
                form.Controls.Find("FullNameInput", true)[0].Text.Trim(),
                form.Controls.Find("ContactInput", true)[0].Text.Trim(),
                form.Controls.Find("AddressInput", true)[0].Text.Trim()
            );

            if (string.IsNullOrWhiteSpace(borrower.FullName))
            {
                MessageBox.Show("Full name is required.");
                return;
            }

            borrowerService.SaveBorrower(borrower);

            MessageBox.Show("Borrower registered successfully!");

            LoadBorrowers();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Error registering borrower: " + ex.Message
            );
        }
    }

    // EDIT SELECTED BORROWER
    private void EditBorrower()
    {
        int? borrowerID = GetSelectedBorrowerID();

        if (borrowerID == null)
            return;

        try
        {
            var borrower = borrowerService.GetBorrowerByID(
                borrowerID.Value
            );

            using var form = CreateBorrowerEditor(
                "Edit Borrower",
                borrower.FullName,
                borrower.ContactNumber,
                borrower.Address
            );

            if (form.ShowDialog() != DialogResult.OK)
                return;

            borrower.UpdateBorrower(
                form.Controls.Find("FullNameInput", true)[0].Text.Trim(),
                form.Controls.Find("ContactInput", true)[0].Text.Trim(),
                form.Controls.Find("AddressInput", true)[0].Text.Trim()
            );

            if (string.IsNullOrWhiteSpace(borrower.FullName))
            {
                MessageBox.Show("Full name is required.");
                return;
            }

            borrowerService.UpdateBorrower(borrower);

            MessageBox.Show("Borrower updated successfully!");

            LoadBorrowers();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Error updating borrower: " + ex.Message
            );
        }
    }

    // CREATE THE REGISTER / EDIT DIALOG
    private Form CreateBorrowerEditor(
        string title,
        string fullName,
        string contactNumber,
        string address)
    {
        var form = new Form
        {
            Text = title,
            Size = new Size(400, 320),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        };

        var nameLabel = new Label
        {
            Text = "Full Name",
            Location = new Point(20, 20),
            AutoSize = true
        };

        var nameInput = new TextBox
        {
            Name = "FullNameInput",
            Text = fullName,
            Location = new Point(20, 45),
            Width = 340
        };

        var contactLabel = new Label
        {
            Text = "Contact Number",
            Location = new Point(20, 85),
            AutoSize = true
        };

        var contactInput = new TextBox
        {
            Name = "ContactInput",
            Text = contactNumber,
            Location = new Point(20, 110),
            Width = 340
        };

        var addressLabel = new Label
        {
            Text = "Address",
            Location = new Point(20, 150),
            AutoSize = true
        };

        var addressInput = new TextBox
        {
            Name = "AddressInput",
            Text = address,
            Location = new Point(20, 175),
            Width = 340
        };

        var save = new Button
        {
            Text = "Save",
            Location = new Point(190, 225),
            Width = 80,
            DialogResult = DialogResult.OK
        };

        var cancel = new Button
        {
            Text = "Cancel",
            Location = new Point(280, 225),
            Width = 80,
            DialogResult = DialogResult.Cancel
        };

        form.Controls.AddRange(new Control[]
        {
            nameLabel, nameInput,
            contactLabel, contactInput,
            addressLabel, addressInput,
            save, cancel
        });

        form.AcceptButton = save;
        form.CancelButton = cancel;

        return form;
    }

    // VIEW BORROWING HISTORY
    private void ViewBorrowingHistory()
    {
        int? borrowerID = GetSelectedBorrowerID();

        if (borrowerID == null)
            return;

        try
        {
            var borrower = borrowerService.GetBorrowerByID(
                borrowerID.Value
            );

            var history = borrowerService.GetBorrowingHistory(
                borrowerID.Value
            );

            var form = new Form
            {
                Text = "Borrowing History - " + borrower.FullName,
                Size = new Size(850, 450),
                StartPosition = FormStartPosition.CenterParent
            };

            var historyGrid = Ui.Grid();

            Ui.AddColumns(
                historyGrid,
                "Transaction ID",
                "Book Title",
                "Borrowed Date",
                "Due Date",
                "Return Date",
                "Status"
            );

            historyGrid.Dock = DockStyle.Fill;
            historyGrid.ReadOnly = true;
            historyGrid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            foreach (var item in history)
            {
                historyGrid.Rows.Add(
                    item.TransactionID,
                    item.BookTitle,
                    item.BorrowedDate,
                    item.DueDate,
                    item.ReturnDate,
                    item.Status
                );
            }

            form.Controls.Add(historyGrid);

            form.ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Error loading borrowing history: " + ex.Message
            );
        }
    }
}
