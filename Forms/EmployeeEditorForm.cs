using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibTrack;

public class EmployeeEditorForm : Form
{
    private readonly TextBox nameText = new();
    private readonly ComboBox positionCombo = new();
    private readonly TextBox contactText = new();

    private readonly EmployeeService employeeService = new();

    private readonly int employeeID;
    private readonly bool isEdit;

    public EmployeeEditorForm(Employee? existingEmployee = null)
    {
        isEdit = existingEmployee != null;
        employeeID = existingEmployee?.EmployeeID ?? 0;

        Text = isEdit ? "Edit Employee" : "Add Employee";
        Size = new Size(420, 330);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 2,
            RowCount = 5
        };

        panel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 110));

        panel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        nameText.Width = 230;

        positionCombo.DropDownStyle =
            ComboBoxStyle.DropDownList;

        positionCombo.Items.AddRange(
            Enum.GetNames(typeof(Position)));

        contactText.Width = 230;

        AddField(panel, "Full Name:", nameText, 0);
        AddField(panel, "Position:", positionCombo, 1);
        AddField(panel, "Contact Number:", contactText, 2);

        var saveButton = new Button
        {
            Text = isEdit ? "Save Changes" : "Add Employee",
            Width = 115,
            Height = 35
        };

        saveButton.Click += SaveEmployee;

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

        panel.Controls.Add(buttons, 1, 3);

        Controls.Add(panel);

        AcceptButton = saveButton;
        CancelButton = cancelButton;

        if (existingEmployee != null)
        {
            nameText.Text = existingEmployee.FullName;
            positionCombo.SelectedItem =
                existingEmployee.Position.ToString();

            contactText.Text = existingEmployee.ContactNumber;
        }
        else
        {
            positionCombo.SelectedIndex = 0;
        }
    }

    private void AddField(
        TableLayoutPanel panel,
        string label,
        Control input,
        int row)
    {
        panel.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 55));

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

    private void SaveEmployee(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(nameText.Text))
        {
            MessageBox.Show("Please enter the employee's name.");
            return;
        }

        if (positionCombo.SelectedItem == null)
        {
            MessageBox.Show("Please select an employee position.");
            return;
        }

        Position selectedPosition =
            Enum.Parse<Position>(
                positionCombo.SelectedItem.ToString()!);

        var employee = new Employee(
            employeeID,
            nameText.Text.Trim(),
            selectedPosition,
            contactText.Text.Trim()
        );

        try
        {
            if (isEdit)
                employeeService.UpdateEmployee(employee);
            else
                employeeService.AddEmployee(employee);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Employee Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}