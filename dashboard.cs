
using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagementApp;

namespace LibTrack
{
    public class Dashboard : Form
    {
        private Panel mainPanel;
        private Form activeForm;

        public Dashboard()
        {
            InitializeDashboard();
            ShowDashboard();
        }

        private void InitializeDashboard()
        {
            Text = "LibTrack - Library Management System";
            Size = new Size(1200, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(238, 238, 238);

            // SIDEBAR
            Panel sidebar = new Panel();
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 230;
            sidebar.BackColor = Color.White;

            Label logo = new Label();
            logo.Text = "▰ LibTrack";
            logo.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            logo.Location = new Point(25, 35);
            logo.AutoSize = true;
            sidebar.Controls.Add(logo);

            string[] menus =
            {
                "Dashboard", "Books", "Book Copies",
                "Categories", "Borrowers", "Transactions",
                "Payments", "Employees", "Attendance",
                "Reports", "Settings"
            };

            int y = 115;

            foreach (string menu in menus)
            {
                Button btn = new Button();
                btn.Text = menu;
                btn.Location = new Point(15, y);
                btn.Size = new Size(195, 43);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;

                btn.BackColor = menu == "Dashboard"
                    ? Color.Black : Color.White;

                btn.ForeColor = menu == "Dashboard"
                    ? Color.White : Color.Black;

                // BUTTON CONNECTIONS
                if (menu == "Dashboard")
                {
                    btn.Click += (s, e) => ShowDashboard();
                }
                else if (menu == "Books")
                {
                    btn.Click += (s, e) =>
                        OpenChildForm(new BookForm());
                }
                else if (menu == "Book Copies")
                {
                    btn.Click += (s, e) =>
                        OpenChildForm(new BookCopyForm());
                }
                else
                {
                    btn.Click += (s, e) =>
                        MessageBox.Show(
                            menu + " is not connected yet.",
                            "LibTrack",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                }

                sidebar.Controls.Add(btn);
                y += 49;
            }

            // MAIN CONTENT PANEL
            mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = Color.FromArgb(238, 238, 238);

            Controls.Add(mainPanel);
            Controls.Add(sidebar);
        }

        // DISPLAY DASHBOARD
        private void ShowDashboard()
        {
            CloseCurrentForm();
            mainPanel.Controls.Clear();

            Label heading = new Label();
            heading.Text = "Welcome to LibTrack";
            heading.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            heading.Location = new Point(40, 30);
            heading.AutoSize = true;
            mainPanel.Controls.Add(heading);

            Label description = new Label();
            description.Text = "Library Management System";
            description.Font = new Font("Segoe UI", 14);
            description.ForeColor = Color.DimGray;
            description.Location = new Point(45, 80);
            description.AutoSize = true;
            mainPanel.Controls.Add(description);

            // DASHBOARD CARDS
            string[] titles =
            {
                "Total Books", "Book Copies",
                "Borrowed Books", "Borrowers"
            };

            string[] values = { "500", "1,200", "85", "320" };

            for (int i = 0; i < titles.Length; i++)
            {
                Panel card = new Panel();
                card.Location = new Point(40 + i * 215, 140);
                card.Size = new Size(195, 140);
                card.BackColor = Color.White;

                Label number = new Label();
                number.Text = values[i];
                number.Font = new Font("Segoe UI", 24, FontStyle.Bold);
                number.Location = new Point(18, 25);
                number.AutoSize = true;

                Label title = new Label();
                title.Text = titles[i];
                title.Location = new Point(18, 85);
                title.AutoSize = true;

                card.Controls.Add(number);
                card.Controls.Add(title);
                mainPanel.Controls.Add(card);
            }

            // MANAGE BOOKS SECTION
            Label recent = new Label();
            recent.Text = "Manage Books";
            recent.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            recent.Location = new Point(40, 320);
            recent.AutoSize = true;
            mainPanel.Controls.Add(recent);

            DataGridView grid = new DataGridView();
            grid.Location = new Point(40, 370);
            grid.Size = new Size(850, 300);
            grid.BackgroundColor = Color.White;
            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;

            grid.Columns.Add("ID", "Book ID");
            grid.Columns.Add("Title", "Book Title");
            grid.Columns.Add("Author", "Author");
            grid.Columns.Add("Category", "Category");
            grid.Columns.Add("Status", "Status");

            grid.Rows.Add("B001", "Clean Code",
                "Robert Martin", "Programming", "Available");

            grid.Rows.Add("B002", "Atomic Habits",
                "James Clear", "Self-Help", "Borrowed");

            mainPanel.Controls.Add(grid);
        }

        // OPEN BOOK OR BOOK COPY FORM INSIDE DASHBOARD
        private void OpenChildForm(Form childForm)
        {
            CloseCurrentForm();
            mainPanel.Controls.Clear();

            activeForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            mainPanel.Controls.Add(childForm);
            childForm.Show();
        }

        // CLOSE PREVIOUSLY OPENED FORM
        private void CloseCurrentForm()
        {
            if (activeForm != null)
            {
                mainPanel.Controls.Remove(activeForm);
                activeForm.Close();
                activeForm.Dispose();
                activeForm = null;
            }
        }
    }
}
