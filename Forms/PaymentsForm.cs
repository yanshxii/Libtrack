using System;
using System.Linq;
using System.Windows.Forms;

namespace LibTrack;

public class PaymentsForm : UserControl
{
    private readonly PaymentService paymentService = new();

    private DataGridView grid = new();
    private TextBox search = new();
    private ComboBox method = new();

    public PaymentsForm()
    {
        BackColor = Ui.Pale;

        Ui.PageHeader(
            this,
            "Payments",
            "Record full payments for paid borrowing and book sales.");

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
            Height = 58
        };

        search = Ui.SearchBox("Search transaction or payment...");
        search.TextChanged += (_, _) => LoadPayments();

        bar.Controls.Add(search);

        method = new ComboBox
        {
            Width = 145,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(4, 7, 4, 4)
        };

        method.Items.AddRange(new object[]
        {
            "All methods",
            "Cash",
            "GCash",
            "Bank Transfer"
        });

        method.SelectedIndex = 0;
        method.SelectedIndexChanged += (_, _) => LoadPayments();

        bar.Controls.Add(method);

        var add = Ui.Button("+ Record Payment", true);
        add.Click += (_, _) => AddPayment();

        bar.Controls.Add(add);

        body.Controls.Add(bar);

        // PAYMENT GRID
        grid = Ui.Grid();

        Ui.AddColumns(
            grid,
            "Payment ID",
            "Transaction ID",
            "Payment Date",
            "Payment Method",
            "Amount",
            "Status");

        grid.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;

        grid.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        body.Controls.Add(grid);
        grid.BringToFront();

        LoadPayments();
    }

    // LOAD PAYMENTS FROM DATABASE
    private void LoadPayments()
    {
        try
        {
            var payments = paymentService.GetAllPayments();

            string keyword = search.Text.Trim();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                payments = payments.Where(p =>
                    p.PaymentId.ToString().Contains(keyword) ||
                    p.TransactionId.ToString().Contains(keyword)
                ).ToList();
            }

            string selectedMethod =
                method.SelectedItem?.ToString() ?? "All methods";

            if (selectedMethod != "All methods")
            {
                payments = payments
                    .Where(p => p.PaymentMethod == selectedMethod)
                    .ToList();
            }

            grid.Rows.Clear();

            foreach (var payment in payments)
            {
                grid.Rows.Add(
                    payment.PaymentId,
                    payment.TransactionId,
                    payment.PaymentDate.ToString("MMM dd, yyyy"),
                    payment.PaymentMethod,
                    $"₱{payment.Amount:N2}",
                    payment.PaymentStatus
                );
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Could not load payments: " + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // RECORD PAYMENT
    private void AddPayment()
    {
        using var form = new PaymentEditorForm();

        if (form.ShowDialog(this) == DialogResult.OK)
        {
            LoadPayments();

            MessageBox.Show(
                "Payment has been recorded!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}