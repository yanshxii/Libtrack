using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagementApp;

namespace LibTrack;

public class PaymentEditorForm : Form
{
    private readonly ComboBox transactionCombo = new();
    private readonly ComboBox methodCombo = new();

    private readonly PaymentService paymentService = new();

    public PaymentEditorForm()
    {
        Text = "Record Payment";
        Size = new Size(440, 300);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 2,
            RowCount = 4
        };

        panel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 120));

        panel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        transactionCombo.DropDownStyle =
            ComboBoxStyle.DropDownList;

        methodCombo.DropDownStyle =
            ComboBoxStyle.DropDownList;

        methodCombo.Items.AddRange(new object[]
        {
            "Cash",
            "GCash",
            "Bank Transfer"
        });

        if (methodCombo.Items.Count > 0)
            methodCombo.SelectedIndex = 0;

        AddField(panel, "Transaction:", transactionCombo, 0);
        AddField(panel, "Payment Method:", methodCombo, 1);

        var saveButton = new Button
        {
            Text = "Record Payment",
            Width = 125,
            Height = 35
        };

        saveButton.Click += SavePayment;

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

        panel.Controls.Add(buttons, 1, 2);

        Controls.Add(panel);

        AcceptButton = saveButton;
        CancelButton = cancelButton;

        LoadTransactions();
    }

    private void AddField(
        TableLayoutPanel panel,
        string label,
        Control input,
        int row)
    {
        panel.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 60));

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

    private void LoadTransactions()
    {
        var transactions =
            paymentService.GetUnpaidTransactions();

        transactionCombo.DataSource = transactions;
        transactionCombo.DisplayMember = "DisplayText";
        transactionCombo.ValueMember = "TransactionId";

        if (transactionCombo.Items.Count > 0)
            transactionCombo.SelectedIndex = 0;
    }

    private void SavePayment(object? sender, EventArgs e)
    {
        if (transactionCombo.SelectedValue == null)
        {
            MessageBox.Show(
                "There are no unpaid transactions available.",
                "No Transactions",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            return;
        }

        if (methodCombo.SelectedItem == null)
        {
            MessageBox.Show("Please select a payment method.");
            return;
        }

        int transactionID =
            Convert.ToInt32(transactionCombo.SelectedValue);

        string paymentMethod =
            methodCombo.SelectedItem.ToString()!;

        var payment = new Payment(
            0,
            transactionID,
            DateOnly.FromDateTime(DateTime.Now),
            paymentMethod
        );

        try
        {
            paymentService.SavePayment(payment);

            MessageBox.Show(
                "Payment recorded successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Payment Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
    private void LoadUnpaidTransactions()
    {
        try
        {
            var transactions = paymentService.GetUnpaidTransactions();

            transactionCombo.DataSource = null;
            transactionCombo.DataSource = transactions;

            transactionCombo.DisplayMember = "DisplayText";
            transactionCombo.ValueMember = "TransactionId";

            if (transactions.Count == 0)
            {
                MessageBox.Show("There are no unpaid transactions.");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Unable to load unpaid transactions: " + ex.Message);
        }
    }
}