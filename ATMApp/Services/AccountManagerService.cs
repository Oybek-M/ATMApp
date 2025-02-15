using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

using ATMApp.Models;
using ATMApp.Interfaces;
using System.Resources;

namespace ATMApp.Services
{
    public class AccountManagerService : IAccountManager
    {
        // Tillarni resurs fayllar orqali ishlatish uchun
        private static ResourceManager rm = new("ATMApp.Resources.Messages", typeof(Program).Assembly);

        private List<User> users = new List<User>();

        public void Register()
        {
            Console.WriteLine(rm.GetString("RegisterProcess") + "...");

            // Foydalanuvchi ma'lumotlarini olish
            Console.Write(rm.GetString("EnterFullName") + ": ");
            string fullName = Console.ReadLine();

            Console.Write(rm.GetString("EnterPhoneNumber") + ": ");
            string phone = Console.ReadLine();

            Console.Write(rm.GetString("EnterPassword") + ": ");
            string password = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine(rm.GetString("RegisterFailed") + " :(");
                return;
            }
            else
            {
                // Foydalanuvchini yaratish
                User newUser = new(fullName, password, phone);
                newUser.LastLogin = DateTime.Now;
                users.Add(newUser);

                Console.Clear();
                Console.WriteLine(rm.GetString("RegisterSuccess") + "!");
            }
        }

        public User Login()
        {
            Console.WriteLine(rm.GetString("LoginProcess") + "...");

            // Foydalanuvchi ma'lumotlarini olish
            Console.Write(rm.GetString("EnterPhoneNumber") + ": ");
            string phone = Console.ReadLine();

            Console.Write(rm.GetString("EnterPassword") + ": ");
            string password = Console.ReadLine();

            // Foydalanuvchini tekshirish va kirish
            User loginUser = users.Find(u => u.Phone == phone && u.Password == password);

            if (loginUser != null)
            {
                loginUser.LastLogin = DateTime.Now;
                Console.Clear();
                Console.WriteLine(rm.GetString("LoginSuccess") + "!");
            }
            else
            {
                Console.Clear();
                Console.WriteLine(rm.GetString("LoginFailed") + " :(");
            }

            return loginUser;
        }

        public void ChangeFullName(User user, string newFullName)
        {
            user.FullName = newFullName;
            Console.WriteLine(rm.GetString("FullNameChanged") + ".");
        }

        public void ChangePhone(User user, string oldPhone, string newPhone)
        {
            if (user.Phone == oldPhone)
            {
                user.Phone = newPhone;
                Console.WriteLine(rm.GetString("PhoneNumberChangedSuccess") + ".");
            }
            else
            {
                Console.WriteLine(rm.GetString("PhoneNumberChangedFailed") + ".");
            }
        }

        public void ChangePassword(User user, string oldPassword, string newPassword)
        {
            if (user.Password == oldPassword)
            {
                user.Password = newPassword;
                Console.WriteLine(rm.GetString("PasswordChangedSuccess") + ".");
            }
            else
            {
                Console.WriteLine(rm.GetString("PasswordChangedFailed") + ".");
            }
        }

        public void ShowTransactionHistory(User user)
        {
            if (user.TransactionHistories.Any())
            {
                Console.WriteLine(rm.GetString("TransactionHistory") + ":");
                foreach (var t in user.TransactionHistories.OrderBy(x => x.TransactionDate))
                {
                    Console.WriteLine($"[{t.TransactionDate}] {t.TransactionType} of {t.Amount} via {t.Method}. {t.Description}");
                }
            }
            else
            {
                Console.WriteLine(rm.GetString("TransactionsNotFound") + ".");
            }
        }
    }
}
