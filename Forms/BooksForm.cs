using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibTrack;

namespace LibTrack;

public class BooksForm : UserControl
{
    private readonly BookService bookService = new();
    private DataGridView grid = new();
    private TextBox search = new();

    public BooksForm()
    {
        BackColor = Ui.Pale;

        Ui.PageHeader(
            this,
            "Books & Copies",
            "Manage book information, categories and individual physical copies.");

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(4, 78, 4, 4)
        };

        Controls.Add(body);

        // TOOLBAR
        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48
        };

        search = Ui.SearchBox("Search title or author...");
        search.TextChanged += (_, _) => LoadBooks();

        toolbar.Controls.Add(search);

        var add = Ui.Button("+ Add Book", true);
        add.Click += (_, _) => AddBook();
        toolbar.Controls.Add(add);

        var addCopies = Ui.Button("+ Add Copies");
        addCopies.Click += (_, _) => AddCopies();
        toolbar.Controls.Add(addCopies);

        var edit = Ui.Button("Edit");
        edit.Click += (_, _) => EditBook();
        toolbar.Controls.Add(edit);

        var remove = Ui.Button("Delete");
        remove.Click += (_, _) => DeleteBook();
        toolbar.Controls.Add(remove);

        body.Controls.Add(toolbar);

        // BOOKS GRID
        grid = Ui.Grid();

        Ui.AddColumns(
            grid,
            "Book ID",
            "Title",
            "Author",
            "Category",
            "Total Copies",
            "Available",
            "Borrowed");

        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        body.Controls.Add(grid);
        grid.BringToFront();

        // LOAD DATABASE RECORDS
        LoadBooks();
    }

    // LOAD BOOKS FROM DATABASE
    private void LoadBooks()
    {
        try
        {
            var books = bookService.GetAllBooks();

            string keyword = search.Text.Trim();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                books = books.Where(b =>
                    b.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    b.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            grid.Rows.Clear();

            foreach (var book in books)
            {
                grid.Rows.Add(
                    book.BookID,
                    book.Title,
                    book.Author,
                    book.Category,
                    book.TotalCopies,
                    book.Available,
                    book.Borrowed
                );
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Could not load books: " + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // ADD BOOK
    private void AddBook()
    {
        using var form = new BookEditorForm();

        if (form.ShowDialog(this) == DialogResult.OK)
        {
            LoadBooks();

            MessageBox.Show(
                "Book added successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
    // ADD PHYSICAL COPIES TO SELECTED BOOK
    private void AddCopies()
    {
        if (grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Please select a book first.");
            return;
        }

        int bookID = Convert.ToInt32(
            grid.SelectedRows[0].Cells[0].Value);

        string title =
            grid.SelectedRows[0].Cells[1].Value?.ToString() ?? "";

        // Create quantity dialog
        using var dialog = new Form
        {
            Text = "Add Book Copies",
            Size = new Size(350, 190),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        };

        var layout = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            Padding = new Padding(15),
            WrapContents = false
        };

        var bookLabel = new Label
        {
            Text = "Book: " + title,
            AutoSize = true,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        var quantityLabel = new Label
        {
            Text = "Number of copies to add:",
            AutoSize = true
        };

        var quantityInput = new NumericUpDown
        {
            Minimum = 1,
            Maximum = 1000,
            Value = 1,
            Width = 100
        };

        var confirm = new Button
        {
            Text = "Add Copies",
            Width = 100,
            DialogResult = DialogResult.OK
        };

        var cancel = new Button
        {
            Text = "Cancel",
            Width = 100,
            DialogResult = DialogResult.Cancel
        };

        var buttons = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight
        };

        buttons.Controls.Add(confirm);
        buttons.Controls.Add(cancel);

        layout.Controls.Add(bookLabel);
        layout.Controls.Add(quantityLabel);
        layout.Controls.Add(quantityInput);
        layout.Controls.Add(buttons);

        dialog.Controls.Add(layout);
        dialog.AcceptButton = confirm;
        dialog.CancelButton = cancel;

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            int quantity = (int)quantityInput.Value;

            bookService.AddCopies(bookID, quantity);

            LoadBooks();

            MessageBox.Show(
                $"{quantity} cop{(quantity == 1 ? "y" : "ies")} added successfully to '{title}'.",
                "Copies Added",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Could not add copies: " + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // EDIT SELECTED BOOK
    private void EditBook()
    {
        if (grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Please select a book to edit.");
            return;
        }

        int bookID = Convert.ToInt32(
            grid.SelectedRows[0].Cells[0].Value);

        var book = bookService.GetBookByID(bookID);

        if (book == null)
        {
            MessageBox.Show("Book record not found.");
            LoadBooks();
            return;
        }

        using var form = new BookEditorForm(book);

        if (form.ShowDialog(this) == DialogResult.OK)
        {
            LoadBooks();

            MessageBox.Show(
                "Book updated successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }

    // DELETE SELECTED BOOK
    
    private void DeleteBook()
    {
        if (grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Please select a book to delete.");
            return;
        }

        int bookID = Convert.ToInt32(
            grid.SelectedRows[0].Cells[0].Value);

        string title =
            grid.SelectedRows[0].Cells[1].Value?.ToString() ?? "";

        int totalCopies = Convert.ToInt32(
            grid.SelectedRows[0].Cells[4].Value);

        string message =
            $"Are you sure you want to delete '{title}'?\n\n" +
            $"Total physical copies: {totalCopies}\n\n" +
            "Copies without transaction history will also be deleted.";

        var confirm = MessageBox.Show(
            $"Are you sure you want to remove '{title}' from the active inventory?\n\n" +
            "Its physical copies and borrowing/sales history will be preserved.",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes)
            return;

        try
        {
            bookService.DeleteBook(bookID);

            LoadBooks();

            MessageBox.Show(
                "Book and its physical copies deleted successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Cannot Delete Book",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}