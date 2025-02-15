using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace ATMApp.Models
{
    public class User : BaseModel
    {
        public string FullName { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }
        public DateTime LastLogin { get; set; }
        public List<Card> Cards { get; set; } = new List<Card>();
        public List<TransactionHistory> TransactionHistories { get; set; } = new List<TransactionHistory>();


        // Konstruktor
        public User(string fullName, string password, string phone)
        {
            FullName = fullName;
            Password = password;
            Phone = phone;
            LastLogin = DateTime.MinValue; // Ilovaga birinchi marta kirgan bo'lsa, LastLogin ni set qilmaslik uchun
        }
    }
}
