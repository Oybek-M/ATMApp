using ATMApp.Models;

namespace ATMApp.Interfaces
{
    public interface ICardManager
    {
        Card CreateCard(User user);
        Card? GetCard(string cardNumber);
        Card? GetCard(User user, string cardNumber);
        void BlockCard(User user, string cardNumber, string pin);
        void UnblockCard(User user, string cardNumber, string pin);
        void ChangeCardPin(User user, string cardNumber, string pin);
        bool Deposit(User user, string cardNumber, double amount);
        bool Withdraw(User user, string cardNumber, string pin, double amount);
    }
}
