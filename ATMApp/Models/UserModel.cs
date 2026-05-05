using System;
using System.Collections.Generic;

namespace ATMApp.Models
{
    public class User : BaseModel
    {
        public string FullName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime LastLogin { get; set; }

        // Navigation properties
        public List<Card> Cards { get; set; } = new List<Card>();
        public List<TransactionHistory> TransactionHistories { get; set; } = new List<TransactionHistory>();
    }
}
