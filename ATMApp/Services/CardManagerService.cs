using System;
using System.Linq;
using System.Resources;

using ATMApp.Data;
using ATMApp.Models;
using ATMApp.Interfaces;

namespace ATMApp.Services
{
    public class CardManagerService : ICardManager
    {
        private static ResourceManager rm = new("ATMApp.Resources.Messages", typeof(Program).Assembly);
        private readonly ATMContext _db;

        public CardManagerService(ATMContext db)
        {
            _db = db;
        }

        public Card CreateCard(User user)
        {
            Console.WriteLine(rm.GetString("CreatingCard") + "...");

            string cardNumber = GenerateUniqueCardNumber();

            Console.Write(rm.GetString("EnterPinForNewCard") + " (bo'sh qoldiring = avtomatik): ");
            string pinInput = Console.ReadLine() ?? "";
            string pin = string.IsNullOrWhiteSpace(pinInput) ? GeneratePIN() : pinInput;

            var newCard = new Card
            {
                Number = cardNumber,
                Pin = pin,
                Balance = 0,
                ExpireAt = DateTime.Now.AddYears(4),
                Blocked = false,
                UserId = user.Id,
                CreatedAt = DateTime.Now
            };

            _db.Cards.Add(newCard);
            _db.SaveChanges();

            // Navigation listni yangilaymiz
            user.Cards.Add(newCard);

            Console.Clear();
            Console.WriteLine(rm.GetString("CardCreatedSuccess") + ".");
            Console.WriteLine(rm.GetString("CardNumber") + ": " + FormatCardNumber(cardNumber));
            Console.WriteLine(rm.GetString("CardPin") + ": " + pin);

            return newCard;
        }

        public Card? GetCard(string cardNumber)
        {
            string num = cardNumber.Replace(" ", "");
            return _db.Cards.FirstOrDefault(c => c.Number == num);
        }

        public Card? GetCard(User user, string cardNumber)
        {
            string num = cardNumber.Replace(" ", "");
            return user.Cards.FirstOrDefault(c => c.Number == num);
        }

        public void BlockCard(User user, string cardNumber, string pin)
        {
            var card = GetCard(user, cardNumber);

            if (card == null)
            {
                Console.WriteLine(rm.GetString("CardBlockedFailed") + ": " + rm.GetString("CardWasNotFound"));
                return;
            }

            if (card.Pin != pin)
            {
                Console.WriteLine(rm.GetString("CardBlockedFailed") + ": PIN kod noto'g'ri.");
                return;
            }

            if (card.Blocked)
            {
                Console.WriteLine("Karta allaqachon bloklangan.");
                return;
            }

            card.Blocked = true;
            _db.SaveChanges();
            Console.Clear();
            Console.WriteLine(rm.GetString("CardBlockedSuccess") + ".");
        }

        public void UnblockCard(User user, string cardNumber, string pin)
        {
            var card = GetCard(user, cardNumber);

            if (card == null)
            {
                Console.WriteLine(rm.GetString("CardUnblockedFailed") + ": " + rm.GetString("CardWasNotFound"));
                return;
            }

            if (card.Pin != pin)
            {
                Console.WriteLine(rm.GetString("CardUnblockedFailed") + ": PIN kod noto'g'ri.");
                return;
            }

            if (!card.Blocked)
            {
                Console.WriteLine("Karta allaqachon faol.");
                return;
            }

            card.Blocked = false;
            _db.SaveChanges();
            Console.Clear();
            Console.WriteLine(rm.GetString("CardUnblockedSuccess") + ".");
        }

        public void ChangeCardPin(User user, string cardNumber, string currentPin)
        {
            var card = GetCard(user, cardNumber);

            if (card == null)
            {
                Console.WriteLine(rm.GetString("CardNotFound") + ".");
                return;
            }

            if (card.Pin != currentPin)
            {
                Console.WriteLine("Joriy PIN kod noto'g'ri.");
                return;
            }

            Console.Write(rm.GetString("EnterNewCardPin") + ": ");
            string newPin = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(newPin) || newPin.Length < 4)
            {
                Console.WriteLine("PIN kod kamida 4 raqamdan iborat bo'lishi kerak.");
                return;
            }

            card.Pin = newPin;
            _db.SaveChanges();
            Console.WriteLine("PIN kod muvaffaqiyatli o'zgartirildi.");
        }

        public bool Deposit(User user, string cardNumber, double amount)
        {
            var card = GetCard(user, cardNumber);

            if (card == null)
            {
                Console.WriteLine(rm.GetString("CardNotFound") + ".");
                return false;
            }

            if (card.Blocked)
            {
                Console.WriteLine(rm.GetString("WithdrawFailed") + ": " + rm.GetString("YourCarsIsBlocked"));
                return false;
            }

            if (amount <= 0)
            {
                Console.WriteLine(rm.GetString("InvalidAmount") + ".");
                return false;
            }

            card.Balance += amount;
            _db.SaveChanges();

            Console.Clear();
            Console.WriteLine(rm.GetString("DepositSucces") + ": +" + amount.ToString("N0") + " UZS");
            Console.WriteLine(rm.GetString("Balance") + ": " + card.Balance.ToString("N0") + " UZS");
            return true;
        }

        public bool Withdraw(User user, string cardNumber, string pin, double amount)
        {
            var card = GetCard(user, cardNumber);

            if (card == null)
            {
                Console.WriteLine(rm.GetString("CardNotFound") + ".");
                return false;
            }

            if (card.Blocked)
            {
                Console.Clear();
                Console.WriteLine(rm.GetString("WithdrawFailed") + ": " + rm.GetString("YourCarsIsBlocked"));
                return false;
            }

            if (card.Pin != pin)
            {
                Console.WriteLine(rm.GetString("WithdrawFailed") + ": PIN kod noto'g'ri.");
                return false;
            }

            if (amount <= 0)
            {
                Console.WriteLine(rm.GetString("InvalidAmount") + ".");
                return false;
            }

            if (amount > card.Balance)
            {
                Console.Clear();
                Console.WriteLine(rm.GetString("WithdrawFailed") + ": Hisobda yetarli mablag' yo'q.");
                return false;
            }

            card.Balance -= amount;
            _db.SaveChanges();

            Console.Clear();
            Console.WriteLine(rm.GetString("WithdrawSucces") + ": -" + amount.ToString("N0") + " UZS");
            Console.WriteLine(rm.GetString("Balance") + ": " + card.Balance.ToString("N0") + " UZS");
            return true;
        }

        // Karta raqamini formatlash: XXXX XXXX XXXX XXXX
        private string FormatCardNumber(string number)
        {
            if (number.Length == 16)
                return $"{number[..4]} {number[4..8]} {number[8..12]} {number[12..]}";
            return number;
        }

        private string GenerateUniqueCardNumber()
        {
            string number;
            do
            {
                // 8600 bilan boshlanadigan 16 xonali raqam
                var rand = new Random();
                number = "8600" + rand.Next(100000000, 999999999).ToString() + rand.Next(100, 999).ToString();
                number = number[..16];
            } while (_db.Cards.Any(c => c.Number == number));

            return number;
        }

        private string GeneratePIN()
        {
            return new Random().Next(1000, 9999).ToString();
        }
    }
}
