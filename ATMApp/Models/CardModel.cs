using System;

namespace ATMApp.Models
{
    public class Card : BaseModel
    {
        public string Number { get; set; } = string.Empty;
        public string Pin { get; set; } = string.Empty;
        public double Balance { get; set; }
        public DateTime ExpireAt { get; set; }
        public bool Blocked { get; set; } = false;

        // Foreign key
        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
