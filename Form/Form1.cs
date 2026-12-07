
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Book Copy Button
            Button btnBookCopy = new Button();

            btnBookCopy.Text = "Book Copies";
            btnBookCopy.Location = new Point(30, 100);
            btnBookCopy.Size = new Size(150, 40);

            btnBookCopy.Click += (sender, e) =>
            {
                BookCopyForm form = new BookCopyForm();
                form.ShowDialog();
            };

            Controls.Add(btnBookCopy);
        }
    }
}
