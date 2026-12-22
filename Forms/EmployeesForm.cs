using System;
using System.Linq;
using System.Windows.Forms;

namespace LibTrack;

public class EmployeesForm : UserControl
{
    private readonly EmployeeService employeeService = new();

    private DataGridView grid = new();
    private TextBox search = new();

    public EmployeesForm()
    {
        BackColor = Ui.Pale;

        Ui.PageHeader(
            this,
            "Employees",
            "Manage library employee details and positions.");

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
            Height = 50
        };

        search = Ui.SearchBox("Search employee name...");
        search.TextChanged += (_, _) => LoadEmployees();

        bar.Controls.Add(search);

        foreach (var item in new[]
        {
            "+ Add Employee",
            "Edit",
            "Remove"
        })
        {
            var b = Ui.Button(item, item.StartsWith("+"));

            if (item == "+ Add Employee")
                b.Click += (_, _) => AddEmployee();

            else if (item == "Edit")
                b.Click += (_, _) => EditEmployee();

            else if (item == "Remove")
                b.Click += (_, _) => RemoveEmployee();

            bar.Controls.Add(b);
        }

        body.Controls.Add(bar);

        // EMPLOYEE GRID
        grid = Ui.Grid();

        Ui.AddColumns(
            grid,
            "Employee ID",
            "Full Name",
            "Position",
            "Contact Number");

        grid.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;

        grid.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        body.Controls.Add(grid);
        grid.BringToFront();

        LoadEmployees();
    }

    // LOAD EMPLOYEES FROM DATABASE
    private void LoadEmployees()
    {
        try
        {
            var employees = employeeService.GetAllEmployees();

            string keyword = search.Text.Trim();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                employees = employees
                    .Where(e =>
                        e.FullName.Contains(
                            keyword,
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            grid.Rows.Clear();

            foreach (var employee in employees)
            {
                grid.Rows.Add(
                    employee.EmployeeID,
                    employee.FullName,
                    employee.Position,
                    employee.ContactNumber
                );
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Could not load employees: " + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // ADD EMPLOYEE
    private void AddEmployee()
    {
        using var form = new EmployeeEditorForm();

        if (form.ShowDialog(this) == DialogResult.OK)
        {
            LoadEmployees();

            MessageBox.Show(
                "Employee added successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }

    // EDIT SELECTED EMPLOYEE
    private void EditEmployee()
    {
        if (grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Please select an employee to edit.");
            return;
        }

        int employeeID = Convert.ToInt32(
            grid.SelectedRows[0].Cells[0].Value);

        var employee =
            employeeService.GetEmployeeByID(employeeID);

        if (employee == null)
        {
            MessageBox.Show("Employee record not found.");
            LoadEmployees();
            return;
        }

        using var form = new EmployeeEditorForm(employee);

        if (form.ShowDialog(this) == DialogResult.OK)
        {
            LoadEmployees();

            MessageBox.Show(
                "Employee updated successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }

    // REMOVE SELECTED EMPLOYEE
    private void RemoveEmployee()
    {
        if (grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Please select an employee to remove.");
            return;
        }

        int employeeID = Convert.ToInt32(
            grid.SelectedRows[0].Cells[0].Value);

        string employeeName =
            grid.SelectedRows[0].Cells[1].Value?.ToString() ?? "";

        var confirm = MessageBox.Show(
            $"Are you sure you want to remove {employeeName}?",
            "Confirm Removal",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes)
            return;

        try
        {
            employeeService.RemoveEmployee(employeeID);

            LoadEmployees();

            MessageBox.Show(
                "Employee removed successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Cannot Remove Employee",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}