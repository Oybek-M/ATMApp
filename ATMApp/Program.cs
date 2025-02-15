using System;
using System.IO;
using System.Resources;
using System.Globalization;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

using ATMApp.Data;
using ATMApp.Models;
using ATMApp.Services;
using ATMApp.Interfaces;

namespace ATMApp
{
    class Program
    {
        // Resurs fayllarini
        private static ResourceManager rm = new ResourceManager("ATMApp.Resources.Messages", typeof(Program).Assembly);

        // Tilni o'zgartirish funksiyasi: istalgan paytda chaqirilishi mumkin.
        static void ChangeLanguage()
        {
            Console.Clear();
            Console.WriteLine("Tilni tanlang / Select language / Выберите язык:");
            Console.WriteLine("1. Uzbek");
            Console.WriteLine("2. English");
            Console.WriteLine("3. Русский");
            ConsoleKeyInfo langChoice = Console.ReadKey();
            string cultureName = langChoice.KeyChar switch
            {
                '1' => "uz",
                '2' => "en",
                '3' => "ru",
                _ => "uz"
            };
            CultureInfo.CurrentUICulture = new CultureInfo(cultureName);
            Console.Clear();
            Console.WriteLine(rm.GetString("languageChanged"));
            System.Threading.Thread.Sleep(1000);
        }

        static void Main(string[] args)
        {
            // Konfiguratsiyani o'qish: appsettings.json faylini yuklaydi.
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Dependency Injection (DI) konfiguratsiyasi:
            var services = new ServiceCollection();
            services.AddDbContext<ATMContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("ATMDb")));
            services.AddScoped<IAccountManager, AccountManagerService>();
            services.AddScoped<IBankManager, BankManagerService>();
            services.AddScoped<ICardManager, CardManagerService>();

            var serviceProvider = services.BuildServiceProvider();

            // Servislarni olish:
            var bankManager = serviceProvider.GetService<IBankManager>();
            var cardManager = serviceProvider.GetService<ICardManager>();
            var accountManager = serviceProvider.GetService<IAccountManager>();

            // Dastur ishga tushganda tilni tanlash: bu yerda ham chaqirish mumkin.
            ChangeLanguage();

            while (true)
            {
                Console.Clear();
                Console.WriteLine(rm.GetString("WelcomeMessage"));       // Misol: "Najot Ta'lim Bankiga xush kelibsiz"
                Console.WriteLine("1. " + rm.GetString("MainMenuRegister"));       // Misol: "1. Ro'yxatdan o'tish"
                Console.WriteLine("2. " + rm.GetString("MainMenuLogin"));          // Misol: "2. Tizimga kirish"
                Console.WriteLine("3. " + rm.GetString("MainMenuBankInfo"));       // Misol: "3. Bank ma'lumotlari"
                Console.WriteLine("4. " + rm.GetString("MainMenuClearScreen"));    // Misol: "4. Ekranni tozalash"
                Console.WriteLine("0. Til/Language/Язык");                         // Misol: "0. Change Language"
                Console.WriteLine("-. " + rm.GetString("MainMenuExit"));           // Misol: "-. Chiqish"

                ConsoleKeyInfo choice = Console.ReadKey();

                if (choice.KeyChar == '1')
                {
                    Console.Clear();
                    bankManager.Register();
                }
                else if (choice.KeyChar == '2')
                {
                    Console.Clear();
                    User user = bankManager.Login();
                    if (user == null)
                    {
                        // Agar login muvaffaqiyatsiz bo'lsa, xatolik xabari chiqarilsin.
                        Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                        Console.ReadKey();
                        continue;
                    }

                    // Login muvaffaqiyatli bo'lgach: ikkita bo'lim – Account Settings va Card Settings
                    while (true)
                    {
                        Console.Clear();
                        Console.WriteLine(rm.GetString("SelectCategory") + ":");
                        Console.WriteLine("1. " + rm.GetString("AccountSettings"));
                        Console.WriteLine("2. " + rm.GetString("CardSettings"));
                        Console.WriteLine("0. Til/Language/Язык");
                        Console.WriteLine("-. " + rm.GetString("Logout"));
                        ConsoleKeyInfo categoryChoice = Console.ReadKey();

                        if (categoryChoice.KeyChar == '1') // Account Settings
                        {
                            while (true)
                            {
                                Console.Clear();
                                Console.WriteLine(rm.GetString("AccountSettings") + ":");
                                Console.WriteLine("1. " + rm.GetString("ShowProfile"));
                                Console.WriteLine("2. " + rm.GetString("ChangeFullName"));
                                Console.WriteLine("3. " + rm.GetString("ChangePhoneNumber"));
                                Console.WriteLine("4. " + rm.GetString("ChangePassword"));
                                Console.WriteLine("5. " + rm.GetString("ShowTransactionHistory"));
                                Console.WriteLine("0. Til/Language/Язык");
                                Console.WriteLine("-. " + rm.GetString("ReturnToCategories"));
                                ConsoleKeyInfo accChoice = Console.ReadKey();

                                if (accChoice.KeyChar == '1')
                                {
                                    Console.Clear();
                                    Console.WriteLine($"{rm.GetString("UserID")}: {user.Id}");
                                    Console.WriteLine($"{rm.GetString("FullName")}: {user.FullName}");
                                    Console.WriteLine($"{rm.GetString("PhoneNumber")}: {user.Phone}");
                                    Console.WriteLine($"{rm.GetString("Password")}: {user.Password}");
                                    Console.WriteLine($"{rm.GetString("AccountCreated")}: {user.CreatedAt}");
                                    Console.WriteLine($"{rm.GetString("LastLogin")}: {user.LastLogin}");
                                    Console.WriteLine($"{rm.GetString("CardsCount")}: {user.Cards.Count}");

                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                                else if (accChoice.KeyChar == '2')
                                {
                                    Console.Clear();
                                    Console.WriteLine(rm.GetString("EnterNewFullName") + ": ");
                                    string newFullName = Console.ReadLine();
                                    accountManager.ChangeFullName(user, newFullName);

                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                                else if (accChoice.KeyChar == '3')
                                {
                                    Console.Clear();
                                    Console.WriteLine(rm.GetString("EnterOldPhoneNumber") + ": ");
                                    string oldPhone = Console.ReadLine();
                                    Console.WriteLine(rm.GetString("EnterNewPhoneNumber") + ": ");
                                    string newPhone = Console.ReadLine();
                                    accountManager.ChangePhone(user, oldPhone, newPhone);

                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                                else if (accChoice.KeyChar == '4')
                                {
                                    Console.Clear();
                                    Console.WriteLine(rm.GetString("EnterOldPassword") + ": ");
                                    string oldPass = Console.ReadLine();
                                    Console.WriteLine(rm.GetString("EnterNewPassword") + ": ");
                                    string newPass = Console.ReadLine();
                                    accountManager.ChangePassword(user, oldPass, newPass);

                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                                else if (accChoice.KeyChar == '5')
                                {
                                    Console.Clear();
                                    accountManager.ShowTransactionHistory(user);

                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                                else if (accChoice.KeyChar == '0')
                                {
                                    ChangeLanguage();
                                }
                                else if (accChoice.KeyChar == '-')
                                {
                                    break;
                                }
                                else
                                {
                                    Console.Clear();
                                    Console.WriteLine(rm.GetString("InvalidChoice"));
                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                            }
                        }
                        else if (categoryChoice.KeyChar == '2') // Card Settings
                        {
                            while (true)
                            {
                                Console.Clear();
                                Console.WriteLine(rm.GetString("CardSettings") + ":");
                                Console.WriteLine("1. " + rm.GetString("CreatCard"));
                                Console.WriteLine("2. " + rm.GetString("BlockCard"));
                                Console.WriteLine("3. " + rm.GetString("UnblockCard"));
                                Console.WriteLine("4. " + rm.GetString("ChangeCardPin"));
                                Console.WriteLine("5. " + rm.GetString("ShowAllCards")); 
                                Console.WriteLine("6. " + rm.GetString("ShowBalance"));
                                Console.WriteLine("7. " + rm.GetString("ShowAllBalance"));
                                Console.WriteLine("8. " + rm.GetString("Deposit"));
                                Console.WriteLine("9. " + rm.GetString("Withdrawal"));
                                Console.WriteLine("0. Til/Language/Язык");
                                Console.WriteLine("-. " + rm.GetString("ReturnToCategories"));
                                ConsoleKeyInfo cardChoice = Console.ReadKey();

                                if (cardChoice.KeyChar == '1')
                                {
                                    Console.Clear();
                                    bankManager.CreateCard(user);

                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                                else if (cardChoice.KeyChar == '2')
                                {
                                    Console.Clear();
                                    Console.WriteLine(rm.GetString("EnteCardNumber") + ": ");
                                    string cardNumber = Console.ReadLine();
                                    Console.WriteLine(rm.GetString("EnteCardPin") + ": ");
                                    string pin = Console.ReadLine();
                                    bankManager.BlockCard(user, cardNumber, pin);

                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                                else if (cardChoice.KeyChar == '3')
                                {
                                    Console.Clear();
                                    Console.WriteLine(rm.GetString("EnteCardNumber") + ": ");
                                    string cardNumber = Console.ReadLine();
                                    Console.WriteLine(rm.GetString("EnteCardPin") + ": ");
                                    string pin = Console.ReadLine();
                                    bankManager.UnblockCard(user, cardNumber, pin);

                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                                else if (cardChoice.KeyChar == '4')
                                {
                                    Console.Clear();
                                    Console.WriteLine(rm.GetString("EnteCardNumber") + ": ");
                                    string cardNumber = Console.ReadLine();
                                    Console.WriteLine(rm.GetString("EnteCurrentCardPin") + ": ");
                                    string pin = Console.ReadLine();
                                    cardManager.ChangeCardPin(user, cardNumber, pin);

                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                                else if (cardChoice.KeyChar == '5')
                                {
                                    Console.Clear();
                                    bankManager.ShowCards(user);
                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                                else if (cardChoice.KeyChar == '6')
                                {
                                    Console.Clear();
                                    Console.WriteLine(rm.GetString("EnteCardNumber") + ": ");
                                    string cardNumber = Console.ReadLine();
                                    bankManager.ShowBalance(user, cardNumber);
                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                                else if (cardChoice.KeyChar == '7')
                                {
                                    Console.Clear();
                                    bankManager.ShowAllBalance(user);
                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                                else if (cardChoice.KeyChar == '8')
                                {
                                    Console.Clear();
                                    Console.WriteLine(rm.GetString("EnteCardNumber") + ": ");
                                    string cardNumber = Console.ReadLine();
                                    Console.WriteLine(rm.GetString("EnterAmount") + ": ");

                                    if (double.TryParse(Console.ReadLine(), out double amount))
                                    {
                                        bankManager.Deposit(user, cardNumber, amount);
                                    }
                                    else
                                    {
                                        Console.WriteLine(rm.GetString("InvalidAmount") + ".");
                                        Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                        Console.ReadKey();
                                    }
                                }
                                else if (cardChoice.KeyChar == '9')
                                {
                                    Console.Clear();
                                    Console.WriteLine(rm.GetString("EnteCardNumber") + ": ");
                                    string cardNumber = Console.ReadLine();
                                    Console.WriteLine(rm.GetString("EnteCardPin") + ": ");
                                    string pin = Console.ReadLine();
                                    Console.WriteLine(rm.GetString("EnterAmount") + ": ");

                                    if (double.TryParse(Console.ReadLine(), out double amount))
                                    {
                                        bankManager.Withdraw(user, cardNumber, pin, amount);
                                    }
                                    else
                                    {
                                        Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                        Console.ReadKey();
                                    }
                                }
                                else if (cardChoice.KeyChar == '0')
                                {
                                    ChangeLanguage();
                                }
                                else if (cardChoice.KeyChar == '-')
                                {
                                    break;
                                }
                                else
                                {
                                    Console.Clear();
                                    Console.WriteLine(rm.GetString("InvalidChoice"));
                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                            }
                        }
                        else if (categoryChoice.KeyChar == '0')
                        {
                            ChangeLanguage();
                        }
                        else if (categoryChoice.KeyChar == '-')
                        {
                            // Logout: qaytish uchun bo'limlardan chiqish
                            break;
                        }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine(rm.GetString("InvalidChoice"));
                            Console.WriteLine(rm.GetString("PressAnyKey") + "...");

                            Console.ReadKey();
                        }
                    }
                }
                else if (choice.KeyChar == '3')
                {
                    Console.Clear();
                    bankManager.ShowBankInfo();
                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                    Console.ReadKey();
                }
                else if (choice.KeyChar == '0')
                {
                    ChangeLanguage();
                }
                else if (choice.KeyChar == '4')
                {
                    Console.Clear();
                }
                
                else if (choice.KeyChar == '-')
                {
                    break;
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine(rm.GetString("InvalidChoice"));
                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                    Console.ReadKey();
                }
            }
        }
    }
}
