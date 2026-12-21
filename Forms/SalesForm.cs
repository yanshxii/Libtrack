namespace LibTrack;

public class SalesForm : UserControl
{
    public SalesForm()
    {
        BackColor = Ui.Pale; Ui.PageHeader(this, "Book Sales", "Record sales of physical copies and remove sold copies from library availability.");
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(4, 78, 4, 4) }; Controls.Add(body);
        var form = new GroupBox { Text = "Record a Sale", Dock = DockStyle.Top, Height = 125, Padding = new Padding(12), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
        var row = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true };
        row.Controls.Add(Field("Available copy", new ComboBox { Width = 190, DropDownStyle = ComboBoxStyle.DropDownList, Items = { "Select copy", "Book B001 - Copy 05" } }));
        row.Controls.Add(Field("Quantity", new NumericUpDown { Width = 80, Minimum = 1, Maximum = 1, Value = 1 }));
        row.Controls.Add(Field("Unit price (₱)", new NumericUpDown { Width = 120, Maximum = 100000, DecimalPlaces = 2 }));
        var record = Ui.Button("Record Sale", true); record.Click += (_, _) => Ui.ShowNotConnected("Record Sale"); row.Controls.Add(record);
        form.Controls.Add(row); body.Controls.Add(form);
        var grid = Ui.Grid(); Ui.AddColumns(grid, "Sale ID", "Date", "Book", "Copy ID", "Quantity", "Unit Price", "Total");
        grid.Rows.Add("S001", "Dec 20, 2026", "The Great Gatsby", "C105", "1", "₱250.00", "₱250.00");
        grid.Rows.Add("S002", "Dec 19, 2026", "1984", "C044", "1", "₱180.00", "₱180.00");
        body.Controls.Add(grid); grid.BringToFront();
    }

    private Control Field(string label, Control input)
    {
        var p = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, Margin = new Padding(5) };
        p.Controls.Add(Ui.Label(label)); p.Controls.Add(input); return p;
    }
}
