
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibTrack
{
    public class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeDashboard();
        }

        private void InitializeDashboard()
        {
            Text = "LibTrack - Library Management System";
            Size = new Size(1200, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(238, 238, 238);

            Panel sidebar = new Panel();
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 230;
            sidebar.BackColor = Color.White;
            Controls.Add(sidebar);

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

                sidebar.Controls.Add(btn);
                y += 49;
            }

            Label heading = new Label();
            heading.Text = "Dashboard";
            heading.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            heading.Location = new Point(270, 30);
            heading.AutoSize = true;
            Controls.Add(heading);

            string[] titles =
            {
                "Total Books", "Book Copies",
                "Borrowed Books", "Borrowers"
            };

            string[] values = { "500", "1,200", "85", "320" };

            for (int i = 0; i < titles.Length; i++)
            {
                Panel card = new Panel();
                card.Location = new Point(270 + i * 215, 110);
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
                Controls.Add(card);
            }

            Label recent = new Label();
            recent.Text = "Manage Books";
            recent.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            recent.Location = new Point(270, 300);
            recent.AutoSize = true;
            Controls.Add(recent);

            DataGridView grid = new DataGridView();
            grid.Location = new Point(270, 350);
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

            Controls.Add(grid);
        }
    }
}
