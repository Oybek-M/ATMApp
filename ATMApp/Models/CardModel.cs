using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System;

namespace ATMApp.Models
{
    public class Card : BaseModel
    {
        public string Number { get; set; }
        public string Pin { get; set; }
        public double Balance { get; set; }
        public DateTime ExpireAt { get; set; }
        public bool Blocked { get; set; }

        // Konstruktor
        public Card(string number, string pin, double balance, DateTime expireAt)
        {
            Number = number;
            Pin = pin;
            Balance = balance;
            ExpireAt = expireAt;
            Blocked = false; // Karta ochiq holatda: false | yopilsa: true
        }
    }
}
