namespace LibTrack;

public class BorrowersForm : UserControl
{
    public BorrowersForm()
    {
        BackColor = Ui.Pale; Ui.PageHeader(this, "Borrowers", "Register borrowers and review their borrowing history.");
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(4, 78, 4, 4) }; Controls.Add(body);
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48 };
        bar.Controls.Add(Ui.SearchBox("Search name or contact..."));
        var add = Ui.Button("+ Register Borrower", true); add.Click += (_, _) => Ui.ShowNotConnected("Register Borrower"); bar.Controls.Add(add);
        var edit = Ui.Button("Edit"); edit.Click += (_, _) => Ui.ShowNotConnected("Edit Borrower"); bar.Controls.Add(edit);
        var history = Ui.Button("Borrowing History"); history.Click += (_, _) => Ui.ShowNotConnected("View Borrowing History"); bar.Controls.Add(history);
        body.Controls.Add(bar);
        var grid = Ui.Grid(); Ui.AddColumns(grid, "Borrower ID", "Full Name", "Contact Number", "Address", "Active Loans");
        grid.Rows.Add("BR001", "Juan Dela Cruz", "09171234567", "Davao City", "2");
        grid.Rows.Add("BR002", "Maria Santos", "09981234567", "Davao City", "1");
        grid.Rows.Add("BR003", "Ana Reyes", "09221234567", "Panabo City", "0");
        body.Controls.Add(grid); grid.BringToFront();
    }
}
