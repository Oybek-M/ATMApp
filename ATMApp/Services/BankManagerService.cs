using System;
using System.Linq;
using System.Resources;

using ATMApp.Data;
using ATMApp.Models;
using ATMApp.Interfaces;

namespace ATMApp.Services
{
    public class BankManagerService : IBankManager
    {
        private static ResourceManager rm = new("ATMApp.Resources.Messages", typeof(Program).Assembly);
        private readonly ATMContext _db;
        private readonly IAccountManager _accountManager;
        private readonly ICardManager _cardManager;

        public BankManagerService(ATMContext db, IAccountManager accountManager, ICardManager cardManager)
        {
            _db = db;
            _accountManager = accountManager;
            _cardManager = cardManager;
        }

        public void Register()
        {
            _accountManager.Register();
        }

        public User? Login()
        {
            return _accountManager.Login();
        }

        public void CreateCard(User user)
        {
            _cardManager.CreateCard(user);
        }

        public void BlockCard(User user, string cardNumber, string pin)
        {
            _cardManager.BlockCard(user, cardNumber, pin);
        }

        public void UnblockCard(User user, string cardNumber, string pin)
        {
            _cardManager.UnblockCard(user, cardNumber, pin);
        }

        public void ShowCards(User user)
        {
            // DB dan yangilangan kartalarni olamiz
            var cards = _db.Cards.Where(c => c.UserId == user.Id).ToList();
            user.Cards = cards;

            if (cards.Any())
            {
                int cnt = 1;
                Console.WriteLine(rm.GetString("YourCards") + ": ");
                foreach (var card in cards)
                {
                    string status = card.Blocked ? "BLOKLANGAN" : "Faol";
                    Console.WriteLine($"{cnt}) {FormatCardNumber(card.Number)} | {rm.GetString("Balance")}: {card.Balance:N0} UZS | PIN: {card.Pin} | {status} | Muddat: {card.ExpireAt:MM/yy}");
                    cnt++;
                }
            }
            else
            {
                Console.WriteLine(rm.GetString("YouNotHaveCards") + ".");
            }
        }

        public void ShowBalance(User user, string cardNumber)
        {
            var card = _db.Cards.FirstOrDefault(c => c.UserId == user.Id && c.Number == cardNumber.Replace(" ", ""));
            if (card != null)
            {
                Console.WriteLine($"{rm.GetString("CardNumber")}: {FormatCardNumber(card.Number)}");
                Console.WriteLine($"{rm.GetString("Balance")}: {card.Balance:N0} UZS");
                Console.WriteLine($"Holat: {(card.Blocked ? "BLOKLANGAN" : "Faol")}");
            }
            else
            {
                Console.WriteLine(rm.GetString("CardNotFound") + ".");
            }
        }

        public void ShowAllBalance(User user)
        {
            var cards = _db.Cards.Where(c => c.UserId == user.Id).ToList();
            double totalBalance = cards.Sum(c => c.Balance);
            Console.WriteLine($"{rm.GetString("TotalBalance")}: {totalBalance:N0} UZS");
            Console.WriteLine($"Kartalar soni: {cards.Count}");
        }

        public void ShowBankInfo()
        {
            // Bank ma'lumotlarini DB dan olamiz yoki standart ko'rsatamiz
            var bank = _db.Banks.FirstOrDefault();
            if (bank != null)
            {
                Console.WriteLine($"{rm.GetString("BankName")}: {bank.Name}");
                Console.WriteLine($"{rm.GetString("BankAddress")}: {bank.Address}");
                Console.WriteLine($"{rm.GetString("BankPhone")}: {bank.Contact}");
            }
            else
            {
                Console.WriteLine($"{rm.GetString("BankName")}: Najot Ta'lim Bank");
                Console.WriteLine($"{rm.GetString("BankAddress")}: Fergana, Uzbekistan");
                Console.WriteLine($"{rm.GetString("BankPhone")}: +998 90 999 99 99");
            }
        }

        public void Deposit(User user, string cardNumber, double amount)
        {
            bool success = _cardManager.Deposit(user, cardNumber, amount);
            if (!success) return;

            var transaction = new TransactionHistory
            {
                TransactionDate = DateTime.Now,
                TransactionType = "Deposit",
                Amount = amount,
                Method = "Card",
                Description = $"Karta {FormatCardNumber(cardNumber.Replace(" ", ""))} ga kirim",
                UserId = user.Id,
                CreatedAt = DateTime.Now
            };
            _db.TransactionHistories.Add(transaction);
            _db.SaveChanges();
            user.TransactionHistories.Add(transaction);
        }

        public void Withdraw(User user, string cardNumber, string pin, double amount)
        {
            bool success = _cardManager.Withdraw(user, cardNumber, pin, amount);
            if (!success) return;

            var transaction = new TransactionHistory
            {
                TransactionDate = DateTime.Now,
                TransactionType = "Withdraw",
                Amount = amount,
                Method = "Card",
                Description = $"Karta {FormatCardNumber(cardNumber.Replace(" ", ""))} dan chiqim",
                UserId = user.Id,
                CreatedAt = DateTime.Now
            };
            _db.TransactionHistories.Add(transaction);
            _db.SaveChanges();
            user.TransactionHistories.Add(transaction);
        }

        public void ShowCash(User user)
        {
            Console.WriteLine("Bu funksiya hali amalga oshirilmagan.");
        }

        private string FormatCardNumber(string number)
        {
            if (number.Length == 16)
                return $"{number[..4]} {number[4..8]} {number[8..12]} {number[12..]}";
            return number;
        }
    }
}
