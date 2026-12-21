namespace LibTrack;

public class EmployeesForm : UserControl
{
    public EmployeesForm()
    {
        BackColor = Ui.Pale; Ui.PageHeader(this, "Employees", "Manage library employee details and positions.");
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(4, 78, 4, 4) }; Controls.Add(body);
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50 };
        bar.Controls.Add(Ui.SearchBox("Search employee name..."));
        foreach (var item in new[] { "+ Add Employee", "Edit", "Remove" })
        {
            var b = Ui.Button(item, item.StartsWith("+")); b.Click += (_, _) => Ui.ShowNotConnected(item); bar.Controls.Add(b);
        }
        body.Controls.Add(bar);
        var grid = Ui.Grid(); Ui.AddColumns(grid, "Employee ID", "Full Name", "Position", "Contact Number");
        grid.Rows.Add("E001", "Alex Rivera", "Manager", "09171234567");
        grid.Rows.Add("E002", "Jamie Cruz", "Librarian", "09981234567");
        grid.Rows.Add("E003", "Patricia Lim", "Assistant", "09221234567");
        body.Controls.Add(grid); grid.BringToFront();
    }
}
