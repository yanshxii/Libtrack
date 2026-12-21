namespace LibTrack;

public class BooksForm : UserControl
{
    public BooksForm()
    {
        BackColor = Ui.Pale;
        Ui.PageHeader(this, "Books & Copies", "Manage book information, categories and individual physical copies.");
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(4, 78, 4, 4) }; Controls.Add(body);
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48 };
        var search = Ui.SearchBox("Search title, author or ISBN...");
        toolbar.Controls.Add(search);
        foreach (var t in new[] { "Category: All", "Availability: All" }) { var c = new ComboBox { Width = 145, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(4, 7, 4, 4) }; c.Items.Add(t); c.SelectedIndex = 0; toolbar.Controls.Add(c); }
        var add = Ui.Button("+ Add Book", true); add.Click += (_, _) => Ui.ShowNotConnected("Add Book"); toolbar.Controls.Add(add);
        var edit = Ui.Button("Edit"); edit.Click += (_, _) => Ui.ShowNotConnected("Edit Book"); toolbar.Controls.Add(edit);
        var remove = Ui.Button("Delete"); remove.Click += (_, _) => Ui.ShowNotConnected("Delete Book"); toolbar.Controls.Add(remove);
        body.Controls.Add(toolbar);
        var grid = Ui.Grid(); Ui.AddColumns(grid, "Book ID", "Title", "Author", "Category", "Total Copies", "Available", "Borrowed");
        grid.Rows.Add("B001", "The Great Gatsby", "F. Scott Fitzgerald", "Fiction", "5", "3", "2");
        grid.Rows.Add("B002", "1984", "George Orwell", "Fiction", "4", "2", "2");
        grid.Rows.Add("B003", "The Hobbit", "J.R.R. Tolkien", "Fantasy", "6", "5", "1");
        body.Controls.Add(grid); grid.BringToFront();
    }
}
