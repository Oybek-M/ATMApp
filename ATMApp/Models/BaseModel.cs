using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace ATMApp.Models
{
    public abstract class BaseModel
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }

        // Konstruktor
        public BaseModel()
        {
            // Id ni avtomatik tarzda generatsiya qilish
            Id = GenerateUniqueId();
            // Hozirgi vaqtini olish
            CreatedAt = DateTime.Now;
        }

        // Avtomatik Id generatsiya qiluvchi metod
        private static int GenerateUniqueId()
        {
            // Bu 'backend' uchun oson bo'lishi uchun algoritm,
            // haqiqiy dasturlashda ishlatilmaydi
            return Math.Abs(Guid.NewGuid().GetHashCode());
        }
    }
}

