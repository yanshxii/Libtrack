
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace LibraryManagementApp
{
    public class BookCopyForm : Form
    {
        TextBox txtCopyID = new TextBox();
        TextBox txtSearch = new TextBox();

        ComboBox cmbBookID = new ComboBox();
        ComboBox cmbStatus = new ComboBox();

        DateTimePicker dtpAcquisitionDate = new DateTimePicker();

        DataGridView dgvCopies = new DataGridView();

        Button btnAdd = new Button();
        Button btnUpdate = new Button();
        Button btnDelete = new Button();
        Button btnClear = new Button();
        Button btnSearch = new Button();

        string selectedCopyID = "";

        public BookCopyForm()
        {
            Text = "LibTrack - Book Copy Management";
            Size = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;

            CreateInterface();
            CreateTable();
            LoadBooks();
            LoadCopies();
        }

        // CREATE INTERFACE
        void CreateInterface()
        {
            Label heading = new Label
            {
                Text = "BOOK COPY MANAGEMENT",
                Font = new Font("Arial", 20, FontStyle.Bold),
                Location = new Point(30, 20),
                AutoSize = true
            };

            Controls.Add(heading);

            AddLabel("Copy ID:", 30, 85);

            txtCopyID.Location = new Point(150, 85);
            txtCopyID.Width = 250;
            Controls.Add(txtCopyID);

            AddLabel("Book:", 30, 130);

            cmbBookID.Location = new Point(150, 125);
            cmbBookID.Width = 250;
            cmbBookID.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(cmbBookID);

            AddLabel("Status:", 30, 175);

            cmbStatus.Location = new Point(150, 170);
            cmbStatus.Width = 250;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbStatus.Items.AddRange(new string[]
            {
                "Available",
                "Borrowed",
                "Sold"
            });

            cmbStatus.SelectedIndex = 0;
            Controls.Add(cmbStatus);

            AddLabel("Acquisition Date:", 30, 220);

            dtpAcquisitionDate.Location = new Point(150, 215);
            dtpAcquisitionDate.Width = 250;
            dtpAcquisitionDate.Format = DateTimePickerFormat.Short;
            Controls.Add(dtpAcquisitionDate);

            ConfigureButton(btnAdd, "Add", 30, 275);
            btnAdd.Click += (s, e) => AddCopy();

            ConfigureButton(btnUpdate, "Update", 125, 275);
            btnUpdate.Click += (s, e) => UpdateCopy();

            ConfigureButton(btnDelete, "Delete", 220, 275);
            btnDelete.Click += (s, e) => DeleteCopy();

            ConfigureButton(btnClear, "Clear", 315, 275);
            btnClear.Click += (s, e) => ClearFields();

            txtSearch.Location = new Point(550, 85);
            txtSearch.Width = 250;
            Controls.Add(txtSearch);

            ConfigureButton(btnSearch, "Search", 810, 82);
            btnSearch.Click += (s, e) => SearchCopies();

            dgvCopies.Location = new Point(30, 340);
            dgvCopies.Size = new Size(910, 240);

            dgvCopies.ReadOnly = true;
            dgvCopies.AllowUserToAddRows = false;
            dgvCopies.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvCopies.MultiSelect = false;
            dgvCopies.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvCopies.CellClick += DgvCopies_CellClick;

            Controls.Add(dgvCopies);
        }

        // ADD LABEL
        void AddLabel(string text, int x, int y)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true
            };

            Controls.Add(label);
        }

        // CONFIGURE BUTTON
        void ConfigureButton(Button button, string text, int x, int y)
        {
            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(85, 32);

            Controls.Add(button);
        }

        // CREATE BOOKCOPY TABLE
        void CreateTable()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"
                    CREATE TABLE IF NOT EXISTS BookCopy (
                        CopyID TEXT PRIMARY KEY,
                        BookID INTEGER NOT NULL,
                        Status TEXT NOT NULL,
                        AcquisitionDate TEXT NOT NULL,
                        FOREIGN KEY (BookID)
                        REFERENCES Books(BookID)
                    )";

                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // LOAD BOOKS INTO COMBOBOX
        void LoadBooks()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql =
                    "SELECT BookID, Title FROM Books ORDER BY Title";

                using (var cmd = new SqliteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    cmbBookID.DataSource = dt;
                    cmbBookID.DisplayMember = "Title";
                    cmbBookID.ValueMember = "BookID";
                }
            }
        }

        // LOAD BOOK COPIES
        void LoadCopies(string search = "")
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT
                        BookCopy.CopyID,
                        BookCopy.BookID,
                        Books.Title AS BookTitle,
                        BookCopy.Status,
                        BookCopy.AcquisitionDate
                    FROM BookCopy
                    INNER JOIN Books
                    ON BookCopy.BookID = Books.BookID
                    WHERE BookCopy.CopyID LIKE $search
                       OR Books.Title LIKE $search
                       OR BookCopy.Status LIKE $search
                    ORDER BY BookCopy.CopyID";

                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "$search", "%" + search + "%");

                    using (var reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        dgvCopies.DataSource = dt;
                    }
                }
            }
        }

        // ADD COPY
        void AddCopy()
        {
            if (string.IsNullOrWhiteSpace(txtCopyID.Text))
            {
                MessageBox.Show("Please enter Copy ID.");
                return;
            }

            if (cmbBookID.SelectedValue == null)
            {
                MessageBox.Show("Please add a book first.");
                return;
            }

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        INSERT INTO BookCopy
                        (CopyID, BookID, Status, AcquisitionDate)
                        VALUES
                        ($id, $book, $status, $date)";

                    using (var cmd = new SqliteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "$id", txtCopyID.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "$book",
                            Convert.ToInt32(cmbBookID.SelectedValue));

                        cmd.Parameters.AddWithValue(
                            "$status", cmbStatus.Text);

                        cmd.Parameters.AddWithValue(
                            "$date",
                            dtpAcquisitionDate.Value.ToString("yyyy-MM-dd"));

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Book copy added successfully!");

                LoadCopies();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // UPDATE COPY
        void UpdateCopy()
        {
            if (selectedCopyID == "")
            {
                MessageBox.Show("Please select a book copy first.");
                return;
            }

            if (cmbBookID.SelectedValue == null)
            {
                MessageBox.Show("Please select a book.");
                return;
            }

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        UPDATE BookCopy
                        SET BookID = $book,
                            Status = $status,
                            AcquisitionDate = $date
                        WHERE CopyID = $id";

                    using (var cmd = new SqliteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "$book",
                            Convert.ToInt32(cmbBookID.SelectedValue));

                        cmd.Parameters.AddWithValue(
                            "$status", cmbStatus.Text);

                        cmd.Parameters.AddWithValue(
                            "$date",
                            dtpAcquisitionDate.Value.ToString("yyyy-MM-dd"));

                        cmd.Parameters.AddWithValue(
                            "$id", selectedCopyID);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Book copy updated successfully!");

                LoadCopies();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // DELETE COPY
        void DeleteCopy()
        {
            if (selectedCopyID == "")
            {
                MessageBox.Show("Please select a book copy first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this book copy?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql =
                        "DELETE FROM BookCopy WHERE CopyID = $id";

                    using (var cmd = new SqliteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "$id", selectedCopyID);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Book copy deleted successfully!");

                LoadCopies();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // SEARCH COPIES
        void SearchCopies()
        {
            LoadCopies(txtSearch.Text.Trim());
        }

        // SELECT COPY FROM TABLE
        void DgvCopies_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvCopies.Rows[e.RowIndex];

            selectedCopyID =
                row.Cells["CopyID"].Value.ToString();

            txtCopyID.Text = selectedCopyID;

            cmbBookID.SelectedValue =
                Convert.ToInt32(row.Cells["BookID"].Value);

            cmbStatus.Text =
                row.Cells["Status"].Value.ToString();

            dtpAcquisitionDate.Value =
                DateTime.Parse(
                    row.Cells["AcquisitionDate"].Value.ToString());
        }

        // CLEAR FIELDS
        void ClearFields()
        {
            txtCopyID.Clear();

            if (cmbBookID.Items.Count > 0)
                cmbBookID.SelectedIndex = 0;

            cmbStatus.SelectedIndex = 0;

            dtpAcquisitionDate.Value = DateTime.Today;

            txtSearch.Clear();

            selectedCopyID = "";

            dgvCopies.ClearSelection();
        }
    }
}
