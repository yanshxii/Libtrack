using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
namespace LibraryManagementApp
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int TransactionId { get; set; }
        public DateOnly PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }

        public Payment(
            int paymentId,
            int transactionId,
            DateOnly paymentDate,
            string paymentMethod)
        {
            PaymentId = paymentId;
            TransactionId = transactionId;
            PaymentDate = paymentDate;
            PaymentMethod = paymentMethod;
            PaymentStatus = "Pending";
        }

        public void RecordPayment()
        {
            if (VerifyPayment())
            {
                PaymentDate = DateOnly.FromDateTime(DateTime.Now);
                PaymentStatus = "Paid";
            }
        }

        public bool VerifyPayment()
        {
            return TransactionId > 0 &&
                !string.IsNullOrWhiteSpace(PaymentMethod);
        }
    }
}