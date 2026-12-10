using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
namespace LibraryManagementApp
{
    public class Payment
    {
        private int PaymentID { get; set; }
        private int TransactionID { get; set; }
        private DateOnly PaymentDate { get; set; }
        private string PaymentMethod { get; set; }
        public Payment(int paymentID, int transactionID,
            DateOnly paymentDate, string paymentMethod)
        {
            PaymentID = paymentID;
            TransactionID = transactionID;
            PaymentDate = paymentDate;
            PaymentMethod = paymentMethod;
        }
        public void recordPayment()
        {
            Console.WriteLine("Recording payment...");
            /*using var connection = Database.GetConnection();
            connection.Open();

            string sql = @"DROP TABLE IF EXISTS attendance_records;";

            using var command = new SqliteCommand(sql, connection);
            using var reader = command.ExecuteReader();
            // Implementation for recording a payment
            /*
            using var connection = Database.GetConnection();
            connection.Open();

            string sql = "INSERT INTO Payment (TransactionID, Amount, PaymentDate, PaymentMethod) VALUES (@transactionID, @amount, #paymentDate, @paymentMethod)";

            using var command = new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
            command.Parameters.AddWithValue("@author", txtAuthor.Text.Trim());
            command.Parameters.AddWithValue("@category", txtCategory.Text.Trim());
            command.Parameters.AddWithValue("@quantity", int.Parse(txtQuantity.Text));

            command.ExecuteNonQuery();

            MessageBox.Show("Book added successfully!");

            ClearFields();
            LoadBooks();
            */
        }
        public void verifyPayment()
        {
            // Implementation for verifying a payment
            /*
            using var connection = Database.GetConnection();
            connection.Open();

            string sql = "SELECT * FROM Payment ORDER BY PaymentID";

            using var command = new SqliteCommand(sql, connection);
            using var reader = command.ExecuteReader();

            DataTable table = new DataTable();
            table.Load(reader);
            */
        }
    }
}