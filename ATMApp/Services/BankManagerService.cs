using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Linq;
using ATMApp.Interfaces;
using ATMApp.Models;
using System.Resources;

namespace ATMApp.Services
{
    public class BankManagerService : IBankManager
    {
        // Tillarni resurs fayllar orqali ishlatish uchun
        private static ResourceManager rm = new("ATMApp.Resources.Messages", typeof(Program).Assembly);

        private Bank bank = new Bank
        (
            "Najot Ta'lim",
            "Fergana, Uzbekistan",
            "+998 90 999 99 99"
        );

        private IAccountManager accountManager = new AccountManagerService();
        private ICardManager cardManager = new CardManagerService();

        public void Register()
        {
            accountManager.Register();
        }

        public User Login()
        {
            return accountManager.Login();
        }

        public void CreateCard(User user)
        {
            cardManager.CreateCard(user);
        }

        public void BlockCard(User user, string cardNumber, string pin)
        {
            cardManager.BlockCard(user, cardNumber, pin);
        }

        public void UnblockCard(User user, string cardNumber, string pin)
        {
            cardManager.UnblockCard(user, cardNumber, pin);
        }

        public void ShowCards(User user)
        {
            if (user.Cards.Any())
            {
                int cnt = 1;
                Console.WriteLine(rm.GetString("YourCards") + ": ");
                foreach (var card in user.Cards)
                {
                    Console.WriteLine($"{cnt}) {rm.GetString("CardNumber") + ": " + card.Number + ", " + rm.GetString("IsBlocked") + ": " + card.Blocked + ", " + rm.GetString("PinCode") + ": " + card.Pin + ", " + rm.GetString("Balance") + ": " + card.Balance}");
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
            var card = user.Cards.FirstOrDefault(c => c.Number == cardNumber);
            if (card != null)
            {
                Console.WriteLine($"{rm.GetString("CardNumber") + ": " + card.Number + ", " + rm.GetString("Balance") + ": " + card.Balance}");
            }
            else
            {
                Console.WriteLine(rm.GetString("CardNotFound") + ".");
            }
        }

        public void ShowAllBalance(User user)
        {
            double totalBalance = user.Cards.Sum(c => c.Balance);
            Console.WriteLine($"{rm.GetString("TotalBalance")}: {totalBalance}");
        }

        public void ShowBankInfo()
        {
            Console.WriteLine($"{rm.GetString("BankName") + ": " + bank.Name}");
            Console.WriteLine($"{rm.GetString("BankAddress") + ": " + bank.Address}");
            Console.WriteLine($"{rm.GetString("BankPhone") + ": " + bank.Contact}");
        }


        public void Deposit(User user, string cardNumber, double amount)
        {
            cardManager.Deposit(user, cardNumber, amount);
            // Transaction record for card deposit
            user.TransactionHistories.Add(new TransactionHistory
            {
                TransactionDate = DateTime.Now,
                TransactionType = "Deposit",
                Amount = amount,
                Method = "Card",
                Description = $"Deposited to card {cardNumber}"
            });
        }

        public void Withdraw(User user, string cardNumber, string pin, double amount)
        {
            cardManager.Withdraw(user, cardNumber, pin, amount);
            // Transaction record for card withdrawal
            user.TransactionHistories.Add(new TransactionHistory
            {
                TransactionDate = DateTime.Now,
                TransactionType = "Withdraw",
                Amount = amount,
                Method = "Card",
                Description = $"Withdrawn from card {cardNumber}"
            });
        }

        public void ShowCash(User user)
        {
            throw new NotImplementedException();
        }
    }
}

