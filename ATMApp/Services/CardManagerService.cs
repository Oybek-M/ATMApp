using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Net.NetworkInformation;
using ATMApp.Interfaces;
using ATMApp.Models;
using System.Resources;

namespace ATMApp.Services
{
    public class CardManagerService : ICardManager
    {
        // Tillarni resurs fayllar orqali ishlatish uchun
        private static ResourceManager rm = new("ATMApp.Resources.Messages", typeof(Program).Assembly);

        private List<Card> cards = new List<Card>();
        private int counter = 1;

        public Card CreateCard(User user)
        {
            Console.WriteLine(rm.GetString("CreatingCard") + "...");

            // Karta raqamini va PIN kodini generatsiya qilish
            string cardNumber = GenerateCardNumber();
            string pin = "";

            Console.WriteLine(rm.GetString("EnterPinForNewCard") + ".");
            string pinCode = Console.ReadLine();

            if (pinCode != "")
            {
                pin = pinCode;
            }
            else
            {
                pin = GeneratePIN();
            }

            // Karta yaratish va saqlash
            Card newCard = new Card(cardNumber, pin, 0, DateTime.Now.AddYears(4));
            user.Cards.Add(newCard);
            cards.Add(newCard);

            Console.Clear();
            Console.WriteLine(rm.GetString("CardCreatedSuccess") + ".");
            Console.WriteLine(rm.GetString("CardNumber") + ": " + cardNumber);
            Console.WriteLine(rm.GetString("CardPin") + ": " + pin);

            return newCard;
        }

        public Card GetCard(string cardNumber)
        {
            return cards.Find(card => card.Number == cardNumber);
        }

        public Card GetCard(User user, string cardNumber)
        {

            return user.Cards.Find(card => card.Number == cardNumber);
        }

        public void BlockCard(User user, string cardNumber, string pin)
        {

            string cardNum = cardNumber.Replace(" ", "");

            Card card = GetCard(user, cardNum);

            if (card != null)
            {
                if (card.Pin == pin)
                {
                    card.Blocked = true;
                    Console.Clear();
                    Console.WriteLine(rm.GetString("CardBlockedSuccess") + ".");
                }
                else
                {
                    Console.WriteLine(rm.GetString("CardBlockedFailed") + ": " + rm.GetString("CardPin"));
                }
            }
            else
            {
                Console.Clear();
                Console.WriteLine(rm.GetString("CardBlockedFailed") + ": " + rm.GetString("CardWasNotFound"));
            }
        }

        public void UnblockCard(User user, string cardNumber, string pin)
        {
            string cardNum = cardNumber.Replace(" ", "");

            Card card = GetCard(user, cardNum);

            if (card != null)
            {
                if (card.Pin == pin)
                {
                    card.Blocked = false;
                    Console.Clear();
                    Console.WriteLine(rm.GetString("CardUnblockedSuccess") + ".");
                }
                else
                {
                    Console.WriteLine(rm.GetString("CardUnblockedFailed") + ": " + rm.GetString("CardPin"));
                }
            }
            else
            {
                Console.Clear();
                Console.WriteLine(rm.GetString("CardUnblockedFailed") + ": " + rm.GetString("CardWasNotFound"));
            }
        }

        public void ChangeCardPin(User user, string cardNumber, string pin)
        {
            string cardNum = cardNumber.Replace(" ", "");

            Card card = GetCard(user, cardNum);

            if (card != null)
            {
                if (card.Pin.Equals(pin))
                {
                    Console.WriteLine(rm.GetString("EnterNewCardPin") + ".");
                    string newPin = Console.ReadLine();
                    card.Pin = newPin;
                }
            } else
            {

            }
        }

        private string GenerateCardNumber()
        {
            // Karta raqamini generatsiya qilish, sizning loyihangizga qarab o'zgartirishingiz mumkin
            return $"860000000000{counter++:D4}";
        }

        private string GeneratePIN()
        {
            // Karta PIN kodini generatsiya qilish, sizning loyihangizga qarab o'zgartirishingiz mumkin
            Random random = new Random();
            return random.Next(1000, 9999).ToString();
        }

        public void Deposit(User user, string cardNumber, double amount)
        {
            //throw new NotImplementedException();
            string cardNum = cardNumber.Replace(" ", "");

            Card card = GetCard(cardNum);
            card.Balance += amount;
            Console.Clear();
            Console.WriteLine(rm.GetString("DepositSucces") + ": +" + amount);
        }

        public void Withdraw(User user, string cardNumber, string pin, double amount)
        {
            //throw new NotImplementedException();
            string cardNum = cardNumber.Replace(" ", "");

            Card card = GetCard(cardNum);
            if (amount <= card.Balance && card.Blocked == false)
            {
                if (card.Pin == pin)
                {
                    card.Balance -= amount;
                    Console.Clear();
                    Console.WriteLine(rm.GetString("WithdrawSucces") + ": -" + amount);
                }
                else
                {
                    Console.WriteLine(rm.GetString("WithdrawFailed" + ": " + rm.GetString("CardPin")));
                }
            }
            else
            {
                Console.Clear();
                if (card.Blocked == true)
                {
                    Console.WriteLine(rm.GetString("WithdrawFailed") + ": " + rm.GetString("YourCarsIsBlocked"));
                }
                else
                {
                    Console.WriteLine(rm.GetString("WithdrawFailed") + "InsufficientFunds" + ".");
                }
            }
        }
    }
}
