using System;
using System.Linq;
using System.Resources;
using Microsoft.EntityFrameworkCore;

using ATMApp.Data;
using ATMApp.Models;
using ATMApp.Interfaces;

namespace ATMApp.Services
{
    public class AccountManagerService : IAccountManager
    {
        private static ResourceManager rm = new("ATMApp.Resources.Messages", typeof(Program).Assembly);
        private readonly ATMContext _db;

        public AccountManagerService(ATMContext db)
        {
            _db = db;
        }

        public void Register()
        {
            Console.WriteLine(rm.GetString("RegisterProcess") + "...");

            Console.Write(rm.GetString("EnterFullName") + ": ");
            string fullName = Console.ReadLine() ?? "";

            Console.Write(rm.GetString("EnterPhoneNumber") + ": ");
            string phone = Console.ReadLine() ?? "";

            Console.Write(rm.GetString("EnterPassword") + ": ");
            string password = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine(rm.GetString("RegisterFailed") + " :(");
                return;
            }

            // Telefon raqami allaqachon mavjudligini tekshirish
            bool phoneExists = _db.Users.Any(u => u.Phone == phone);
            if (phoneExists)
            {
                Console.WriteLine(rm.GetString("RegisterFailed") + ": Bu telefon raqam allaqachon ro'yxatdan o'tgan.");
                return;
            }

            var newUser = new User
            {
                FullName = fullName,
                Password = password,
                Phone = phone,
                LastLogin = DateTime.Now,
                CreatedAt = DateTime.Now
            };

            _db.Users.Add(newUser);
            _db.SaveChanges();

            Console.Clear();
            Console.WriteLine(rm.GetString("RegisterSuccess") + "!");
        }

        public User? Login()
        {
            Console.WriteLine(rm.GetString("LoginProcess") + "...");

            Console.Write(rm.GetString("EnterPhoneNumber") + ": ");
            string phone = Console.ReadLine() ?? "";

            Console.Write(rm.GetString("EnterPassword") + ": ");
            string password = Console.ReadLine() ?? "";

            var loginUser = _db.Users
                .Include(u => u.Cards)
                .Include(u => u.TransactionHistories)
                .FirstOrDefault(u => u.Phone == phone && u.Password == password);

            if (loginUser != null)
            {
                loginUser.LastLogin = DateTime.Now;
                _db.SaveChanges();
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
            if (string.IsNullOrWhiteSpace(newFullName)) return;
            user.FullName = newFullName;
            _db.SaveChanges();
            Console.WriteLine(rm.GetString("FullNameChanged") + ".");
        }

        public void ChangePhone(User user, string oldPhone, string newPhone)
        {
            if (user.Phone != oldPhone)
            {
                Console.WriteLine(rm.GetString("PhoneNumberChangedFailed") + ".");
                return;
            }

            bool phoneExists = _db.Users.Any(u => u.Phone == newPhone && u.Id != user.Id);
            if (phoneExists)
            {
                Console.WriteLine("Bu telefon raqam allaqachon band.");
                return;
            }

            user.Phone = newPhone;
            _db.SaveChanges();
            Console.WriteLine(rm.GetString("PhoneNumberChangedSuccess") + ".");
        }

        public void ChangePassword(User user, string oldPassword, string newPassword)
        {
            if (user.Password != oldPassword)
            {
                Console.WriteLine(rm.GetString("PasswordChangedFailed") + ".");
                return;
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                Console.WriteLine("Yangi parol bo'sh bo'lishi mumkin emas.");
                return;
            }

            user.Password = newPassword;
            _db.SaveChanges();
            Console.WriteLine(rm.GetString("PasswordChangedSuccess") + ".");
        }

        public void ShowTransactionHistory(User user)
        {
            // DB dan yangilangan ma'lumotni olamiz
            var histories = _db.TransactionHistories
                .Where(t => t.UserId == user.Id)
                .OrderBy(t => t.TransactionDate)
                .ToList();

            if (histories.Any())
            {
                Console.WriteLine(rm.GetString("TransactionHistory") + ":");
                foreach (var t in histories)
                {
                    Console.WriteLine($"[{t.TransactionDate:yyyy-MM-dd HH:mm}] {t.TransactionType} | {t.Amount:N0} UZS | {t.Method} | {t.Description}");
                }
            }
            else
            {
                Console.WriteLine(rm.GetString("TransactionsNotFound") + ".");
            }
        }
    }
}
