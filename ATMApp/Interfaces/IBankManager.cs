using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using ATMApp.Models;

namespace ATMApp.Interfaces
{
    public interface IBankManager
    {
        void Register();
        User? Login();
        void CreateCard(User user);
        void BlockCard(User user, string cardNumber, string pin);
        void UnblockCard(User user, string cardNumber, string pin);
        void ShowCards(User user);
        void ShowBalance(User user, string cardNumber);
        void ShowCash(User user);
        void ShowAllBalance(User user);
        void ShowBankInfo();
        void Deposit(User user, string cardNumber, double amount);
        void Withdraw(User user, string cardNumber, string pin, double amount);
    }
}

