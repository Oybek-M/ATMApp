using ATMApp.Models;

namespace ATMApp.Interfaces
{
    public interface IAccountManager
    {
        void Register();
        User? Login();
        void ChangeFullName(User user, string newFullName);
        void ChangePhone(User user, string oldPhone, string newPhone);
        void ChangePassword(User user, string oldPassword, string newPassword);
        void ShowTransactionHistory(User user);
    }
}