using System;

namespace ATMApp.Models
{
    public class TransactionHistory : BaseModel
    {
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; } = string.Empty; // "Deposit" yoki "Withdraw"
        public double Amount { get; set; }
        public string Method { get; set; } = string.Empty; // "Card" yoki "Cash"
        public string Description { get; set; } = string.Empty;

        // Foreign key
        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
