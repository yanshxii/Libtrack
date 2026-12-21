namespace LibTrack;

public class PaymentsForm : UserControl
{
    public PaymentsForm()
    {
        BackColor = Ui.Pale; Ui.PageHeader(this, "Payments", "Record full payments for paid borrowing and book sales.");
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(4, 78, 4, 4) }; Controls.Add(body);
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58 };
        bar.Controls.Add(Ui.SearchBox("Search transaction or payment..."));
        var method = new ComboBox { Width = 145, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(4, 7, 4, 4) };
        method.Items.AddRange(new object[] { "All methods", "Cash", "GCash", "Bank Transfer" }); method.SelectedIndex = 0; bar.Controls.Add(method);
        var add = Ui.Button("+ Record Payment", true); add.Click += (_, _) => Ui.ShowNotConnected("Record Payment"); bar.Controls.Add(add);
        body.Controls.Add(bar);
        var grid = Ui.Grid(); Ui.AddColumns(grid, "Payment ID", "Transaction ID", "Payment Date", "Payment Method", "Amount", "Status");
        grid.Rows.Add("P001", "T001", "Dec 20, 2026", "Cash", "₱250.00", "Paid");
        grid.Rows.Add("P002", "T004", "Dec 20, 2026", "GCash", "₱20.00", "Paid");
        body.Controls.Add(grid); grid.BringToFront();
    }
}
