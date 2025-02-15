using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System;
using ATMApp.Models;

namespace ATMApp.Interfaces
{
    public interface ICardManager
    {
        Card CreateCard(User user);
        Card GetCard(string cardNumber);
        Card GetCard(User user, string cardNumber);
        void BlockCard(User user, string cardNumber, string pin);
        void UnblockCard(User user, string cardNumber, string pin);
        void ChangeCardPin(User user, string cardNumber, string pin);
        void Deposit(User user, string cardNumber, double amount);
        void Withdraw(User user, string cardNumber, string pin, double amount);
    }
}
