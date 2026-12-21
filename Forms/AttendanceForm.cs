namespace LibTrack;

public class AttendanceForm : UserControl
{
    public AttendanceForm()
    {
        BackColor = Ui.Pale; Ui.PageHeader(this, "Employee Attendance", "Record attendance using the library's morning and afternoon time windows.");
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(4, 78, 4, 4) }; Controls.Add(body);
        var clock = new GroupBox { Text = "Attendance Clock", Dock = DockStyle.Top, Height = 155, Padding = new Padding(12), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
        var row = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true };
        row.Controls.Add(Field("Employee", new ComboBox { Width = 210, DropDownStyle = ComboBoxStyle.DropDownList, Items = { "Select employee", "Alex Rivera", "Jamie Cruz", "Patricia Lim" } }));
        row.Controls.Add(Field("Current time (test/demo)", new DateTimePicker { Format = DateTimePickerFormat.Time, ShowUpDown = true }));
        var timeIn = Ui.Button("Record Time In", true); timeIn.Click += (_, _) => Ui.ShowNotConnected("Record Time In - validate the selected time against your attendance rules."); row.Controls.Add(timeIn);
        var timeOut = Ui.Button("Record Time Out"); timeOut.Click += (_, _) => Ui.ShowNotConnected("Record Time Out - validate the selected time against your attendance rules."); row.Controls.Add(timeOut);
        clock.Controls.Add(row); body.Controls.Add(clock);
        var rules = new Label { Dock = DockStyle.Top, Height = 58, Text = "Morning: Present 7:30–8:04 | Late 8:05–11:59 | Time-out 12:00–12:15     •     Afternoon: Present 12:45–12:59 | Late 13:00–16:59 | Time-out 17:00–17:30", ForeColor = Ui.Muted, Font = new Font("Segoe UI", 9), Padding = new Padding(8), TextAlign = ContentAlignment.MiddleLeft };
        body.Controls.Add(rules);
        var grid = Ui.Grid(); Ui.AddColumns(grid, "Date", "Employee", "Morning In", "Morning Out", "Afternoon In", "Afternoon Out", "Attendance");
        grid.Rows.Add("Dec 21, 2026", "Alex Rivera", "07:45", "12:05", "12:50", "17:10", "Present");
        grid.Rows.Add("Dec 21, 2026", "Jamie Cruz", "08:12", "12:10", "13:05", "17:15", "Late");
        body.Controls.Add(grid); grid.BringToFront();
    }

    private Control Field(string label, Control input)
    {
        var p = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, Margin = new Padding(5) };
        p.Controls.Add(Ui.Label(label)); p.Controls.Add(input); return p;
    }
}
