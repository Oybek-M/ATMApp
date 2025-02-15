using System;

namespace ATMApp.Models
{
    public class TransactionHistory : BaseModel
    {
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; } // "Deposit" yoki "Withdraw"
        public double Amount { get; set; }
        public string Method { get; set; } // "Card" yoki "Cash"
        public string Description { get; set; }
    }
}
