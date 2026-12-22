using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagementApp;

namespace LibTrack;

public class BookEditorForm : Form
{
    private readonly TextBox titleText = new();
    private readonly TextBox authorText = new();
    private readonly TextBox descriptionText = new();
    private readonly ComboBox categoryCombo = new();

    private readonly BookService bookService = new();

    private readonly int bookID;
    private readonly bool isEdit;

    public Book? ResultBook { get; private set; }

    public BookEditorForm(Book? existingBook = null)
    {
        isEdit = existingBook != null;
        bookID = existingBook?.BookID ?? 0;

        Text = isEdit ? "Edit Book" : "Add Book";
        Size = new Size(430, 430);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 2,
            RowCount = 6
        };

        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        titleText.Width = 240;
        authorText.Width = 240;
        descriptionText.Multiline = true;
        descriptionText.Height = 75;
        descriptionText.Width = 240;

        categoryCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        categoryCombo.Width = 240;

        AddField(panel, "Title:", titleText, 0);
        AddField(panel, "Author:", authorText, 1);
        AddField(panel, "Category:", categoryCombo, 2);
        AddField(panel, "Description:", descriptionText, 3);

        var saveButton = new Button
        {
            Text = isEdit ? "Save Changes" : "Add Book",
            Width = 110,
            Height = 35
        };

        saveButton.Click += SaveBook;

        var cancelButton = new Button
        {
            Text = "Cancel",
            Width = 90,
            Height = 35,
            DialogResult = DialogResult.Cancel
        };

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft
        };

        buttons.Controls.Add(cancelButton);
        buttons.Controls.Add(saveButton);

        panel.Controls.Add(buttons, 1, 4);

        Controls.Add(panel);

        AcceptButton = saveButton;
        CancelButton = cancelButton;

        LoadCategories();

        if (existingBook != null)
        {
            titleText.Text = existingBook.Title;
            authorText.Text = existingBook.Author;
            descriptionText.Text = existingBook.Description;

            categoryCombo.SelectedValue = existingBook.CategoryID;
        }
    }

    private void AddField(
        TableLayoutPanel panel,
        string label,
        Control input,
        int row)
    {
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));

        panel.Controls.Add(
            new Label
            {
                Text = label,
                AutoSize = true,
                Anchor = AnchorStyles.Left
            }, 0, row);

        input.Dock = DockStyle.Fill;
        panel.Controls.Add(input, 1, row);
    }

    private void LoadCategories()
    {
        var categories = bookService.GetCategories();

        categoryCombo.DataSource = categories;
        categoryCombo.DisplayMember = "CategoryName";
        categoryCombo.ValueMember = "CategoryID";

        if (categories.Count > 0 && !isEdit)
            categoryCombo.SelectedIndex = 0;
    }

    private void SaveBook(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(titleText.Text) ||
            string.IsNullOrWhiteSpace(authorText.Text))
        {
            MessageBox.Show(
                "Please enter the book title and author.",
                "Missing Information",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        if (categoryCombo.SelectedValue == null)
        {
            MessageBox.Show(
                "Please add or select a book category first.",
                "Category Required",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        int categoryID = Convert.ToInt32(categoryCombo.SelectedValue);

        ResultBook = new Book(
            bookID,
            titleText.Text.Trim(),
            authorText.Text.Trim(),
            categoryID,
            descriptionText.Text.Trim()
        );

        try
        {
            if (isEdit)
                bookService.UpdateBook(ResultBook);
            else
                bookService.AddBook(ResultBook);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Book Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}