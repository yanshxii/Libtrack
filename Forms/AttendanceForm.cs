
namespace LibTrack;

public class AttendanceForm : UserControl
{
    public AttendanceForm()
    {
        var attendanceService = new AttendanceService();

        BackColor = Ui.Pale;

        Ui.PageHeader(
            this,
            "Employee Attendance",
            "Record attendance using the library's morning and afternoon time windows.");

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(4, 78, 4, 4)
        };

        Controls.Add(body);

        var clock = new GroupBox
        {
            Text = "Attendance Clock",
            Dock = DockStyle.Top,
            Height = 155,
            Padding = new Padding(12),
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        var row = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = true
        };

        var employeeCombo = new ComboBox
        {
            Width = 210,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        var employees = attendanceService.GetEmployeesForAttendance();

        employees.Insert(0, new EmployeeAttendanceOption
        {
            EmployeeID = 0,
            FullName = "Select employee"
        });

        employeeCombo.DataSource = employees;
        employeeCombo.DisplayMember = "FullName";
        employeeCombo.ValueMember = "EmployeeID";

        // Select the placeholder only if the ComboBox has items.
        if (employeeCombo.Items.Count > 0)
        {
            employeeCombo.SelectedIndex = 0;
        }

        row.Controls.Add(Field("Employee", employeeCombo));

        // Time picker for actual attendance time or testing.
        var timePicker = new DateTimePicker
        {
            Width = 150,
            Format = DateTimePickerFormat.Time,
            ShowUpDown = true,
            Value = DateTime.Now
        };

        row.Controls.Add(Field("Attendance time", timePicker));

        var grid = Ui.Grid();

        Ui.AddColumns(
            grid,
            "Date",
            "Employee",
            "Morning In",
            "Morning Out",
            "Afternoon In",
            "Afternoon Out",
            "Attendance");

        // Display the database records.
        void RefreshAttendanceGrid()
        {
            grid.Rows.Clear();

            var records = attendanceService.GetAllAttendance();

            foreach (var record in records)
            {
                string morningStatus =
                    record.MorningStatus?.ToString() ?? "Not recorded";

                string afternoonStatus =
                    record.AfternoonStatus?.ToString() ?? "Not recorded";

                if (record.MorningTimeOut.HasValue)
                    morningStatus += " (Done)";

                if (record.AfternoonTimeOut.HasValue)
                    afternoonStatus += " (Done)";

                string attendanceStatus =
                    $"Morning: {morningStatus} | Afternoon: {afternoonStatus}";

                grid.Rows.Add(
                    record.AttendanceDate.ToString("MMM dd, yyyy"),
                    record.FullName,
                    record.MorningTimeIn?.ToString("hh:mm tt") ?? "-",
                    record.MorningTimeOut?.ToString("hh:mm tt") ?? "-",
                    record.AfternoonTimeIn?.ToString("hh:mm tt") ?? "-",
                    record.AfternoonTimeOut?.ToString("hh:mm tt") ?? "-",
                    attendanceStatus
                );
            }
        }

        // Get the selected employee's actual database ID.
        int GetSelectedEmployeeID()
        {
            if (employeeCombo.SelectedValue == null)
                return 0;

            return Convert.ToInt32(employeeCombo.SelectedValue);
        }

        var timeIn = Ui.Button("Record Time In", true);

        timeIn.Click += (_, _) =>
        {
            int employeeID = GetSelectedEmployeeID();

            if (employeeID <= 0)
            {
                MessageBox.Show("Please select an employee.");
                return;
            }

            TimeOnly selectedTime =
                TimeOnly.FromDateTime(timePicker.Value);

            bool success;

            if (selectedTime >= new TimeOnly(7, 30) &&
                selectedTime <= new TimeOnly(11, 59, 59))
            {
                success = attendanceService.RecordMorningTimeIn(
                    employeeID, selectedTime);
            }
            else if (selectedTime >= new TimeOnly(12, 45) &&
                     selectedTime <= new TimeOnly(16, 59, 59))
            {
                success = attendanceService.RecordAfternoonTimeIn(
                    employeeID, selectedTime);
            }
            else
            {
                MessageBox.Show(
                    "Time-in is not allowed at the selected time.");
                return;
            }

            if (success)
            {
                MessageBox.Show("Time-in recorded successfully!");
                RefreshAttendanceGrid();
            }
            else
            {
                MessageBox.Show(
                    "Time-in was not recorded. It may already exist or the time may be invalid.");
            }
        };

        row.Controls.Add(timeIn);

        var timeOut = Ui.Button("Record Time Out");

        timeOut.Click += (_, _) =>
        {
            int employeeID = GetSelectedEmployeeID();

            if (employeeID <= 0)
            {
                MessageBox.Show("Please select an employee.");
                return;
            }

            TimeOnly selectedTime =
                TimeOnly.FromDateTime(timePicker.Value);

            bool success;

            if (selectedTime >= new TimeOnly(12, 0) &&
                selectedTime <= new TimeOnly(12, 15))
            {
                success = attendanceService.RecordMorningTimeOut(
                    employeeID, selectedTime);
            }
            else if (selectedTime >= new TimeOnly(17, 0) &&
                     selectedTime <= new TimeOnly(17, 30))
            {
                success = attendanceService.RecordAfternoonTimeOut(
                    employeeID, selectedTime);
            }
            else
            {
                MessageBox.Show(
                    "Time-out is not allowed at the selected time.");
                return;
            }

            if (success)
            {
                MessageBox.Show("Time-out recorded successfully!");
                RefreshAttendanceGrid();
            }
            else
            {
                MessageBox.Show(
                    "Time-out was not recorded. Make sure the employee has already recorded the corresponding time-in.");
            }
        };

        row.Controls.Add(timeOut);

        var refreshButton = Ui.Button("Refresh Attendance");

        refreshButton.Click += (_, _) =>
        {
            RefreshAttendanceGrid();
        };

        row.Controls.Add(refreshButton);

        clock.Controls.Add(row);
        body.Controls.Add(clock);

        var rules = new Label
        {
            Dock = DockStyle.Top,
            Height = 58,
            Text =
                "Morning: Present 7:30–8:04 | Late 8:05–11:59 | Time-out 12:00–12:15     " +
                "•     Afternoon: Present 12:45–12:59 | Late 13:00–16:59 | Time-out 17:00–17:30",
            ForeColor = Ui.Muted,
            Font = new Font("Segoe UI", 9),
            Padding = new Padding(8),
            TextAlign = ContentAlignment.MiddleLeft
        };

        body.Controls.Add(rules);

        grid.Dock = DockStyle.Fill;
        body.Controls.Add(grid);

        // Load existing attendance when the form opens.
        RefreshAttendanceGrid();
    }

    private Control Field(string label, Control input)
    {
        var panel = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            Margin = new Padding(5)
        };

        panel.Controls.Add(Ui.Label(label));
        panel.Controls.Add(input);

        return panel;
    }
}
