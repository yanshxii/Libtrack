using LibraryManagementApp;
using System;
using System.Linq;
using System.Windows.Forms;

namespace LibTrack;

public class SalesForm : UserControl
{
    private readonly SalesService salesService = new SalesService();

    private ComboBox copyCombo = new ComboBox();
    private NumericUpDown quantityInput = new NumericUpDown();
    private NumericUpDown priceInput = new NumericUpDown();
    private DataGridView grid = new DataGridView();

    private List<AvailableCopyOption> availableCopies = new();

    public SalesForm()
    {
        BackColor = Ui.Pale;

        Ui.PageHeader(
            this,
            "Book Sales",
            "Record sales of physical copies and remove sold copies from library availability.");

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(4, 78, 4, 4)
        };

        Controls.Add(body);

        // Sale entry form
        var form = new GroupBox
        {
            Text = "Record a Sale",
            Dock = DockStyle.Top,
            Height = 125,
            Padding = new Padding(12),
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        var row = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = true
        };

        // Available copies
        copyCombo = new ComboBox
        {
            Width = 190,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        row.Controls.Add(Field("Available copy", copyCombo));

        // Quantity
        quantityInput = new NumericUpDown
        {
            Width = 80,
            Minimum = 1,
            Maximum = 1,
            Value = 1
        };

        row.Controls.Add(Field("Quantity", quantityInput));

        // Unit price
        priceInput = new NumericUpDown
        {
            Width = 120,
            Minimum = 0,
            Maximum = 100000,
            DecimalPlaces = 2,
            ThousandsSeparator = true
        };

        row.Controls.Add(Field("Unit price (₱)", priceInput));

        // Record Sale button
        var record = Ui.Button("Record Sale", true);
        record.Click += (_, _) => RecordSale();

        row.Controls.Add(record);

        form.Controls.Add(row);
        body.Controls.Add(form);

        // Sales grid
        grid = Ui.Grid();

        Ui.AddColumns(
            grid,
            "Sale ID",
            "Date",
            "Book",
            "Copy ID",
            "Quantity",
            "Unit Price",
            "Total");

        body.Controls.Add(grid);
        grid.BringToFront();

        // Load database records
        LoadAvailableCopies();
        LoadSales();
    }

    // Load available copies into ComboBox
    private void LoadAvailableCopies()
    {
        try
        {
            availableCopies = salesService.GetAvailableCopies();

            copyCombo.DataSource = null;
            copyCombo.DataSource = availableCopies;
            copyCombo.DisplayMember = "DisplayText";
            copyCombo.ValueMember = "CopyID";

            if (availableCopies.Count == 0)
            {
                MessageBox.Show("There are no available book copies for sale.");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Unable to load available copies: " + ex.Message);
        }
    }

    // Record a sale
    private void RecordSale()
    {
        try
        {
            if (copyCombo.SelectedItem is not AvailableCopyOption selectedCopy)
            {
                MessageBox.Show("Please select an available book copy.");
                return;
            }

            int quantity = (int)quantityInput.Value;
            decimal unitPrice = priceInput.Value;

            // Check how many copies of this book are available.
            int availableCount = availableCopies.Count(
                c => c.BookID == selectedCopy.BookID);

            if (quantity > availableCount)
            {
                MessageBox.Show(
                    $"Only {availableCount} copies of this book are available.");

                return;
            }

            // Create the sale object
            SalesTransaction sale = new SalesTransaction(
                0,
                DateOnly.FromDateTime(DateTime.Now),
                0,
                0,
                selectedCopy.BookID,
                quantity,
                unitPrice
            );

            sale.createSale();

            // Save sale and update copy availability
            salesService.CreateSale(sale, selectedCopy.CopyID);

            MessageBox.Show(
                "Sale recorded successfully!\n" +
                $"Total: ₱{sale.calculateTotal():N2}");

            // Refresh the form
            LoadAvailableCopies();
            LoadSales();

            quantityInput.Value = 1;
            priceInput.Value = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Unable to record sale: " + ex.Message);
        }
    }

    // Display saved sales in DataGridView
    private void LoadSales()
    {
        try
        {
            grid.Rows.Clear();

            var sales = salesService.GetAllSales();

            foreach (var sale in sales)
            {
                grid.Rows.Add(
                    sale.SalesTransactionID,
                    sale.SaleDate.ToString("MMM dd, yyyy"),
                    sale.BookTitle,
                    sale.CopyID == 0 ? "N/A" : sale.CopyID.ToString(),
                    sale.QuantitySold,
                    $"₱{sale.UnitPrice:N2}",
                    $"₱{sale.Total:N2}"
                );
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Unable to load sales records: " + ex.Message);
        }
    }

    // Reusable field layout
    private Control Field(string label, Control input)
    {
        var p = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            Margin = new Padding(5)
        };

        p.Controls.Add(Ui.Label(label));
        p.Controls.Add(input);

        return p;
    }
}