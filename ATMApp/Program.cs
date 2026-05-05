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
        private static ResourceManager rm = new ResourceManager("ATMApp.Resources.Messages", typeof(Program).Assembly);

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
            // Konfiguratsiyani o'qish
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // DI konfiguratsiyasi
            var services = new ServiceCollection();

            services.AddDbContext<ATMContext>(options =>
                options.UseSqlite(configuration.GetConnectionString("ATMDb")));

            services.AddScoped<IAccountManager, AccountManagerService>();
            services.AddScoped<ICardManager, CardManagerService>();
            services.AddScoped<IBankManager, BankManagerService>();

            var serviceProvider = services.BuildServiceProvider();

            // DB ni yaratish va migratsiyalarni qo'llash
            using (var scope = serviceProvider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ATMContext>();
                db.Database.EnsureCreated();

                // Bank ma'lumotlarini seed qilish
                if (!db.Banks.Any())
                {
                    db.Banks.Add(new Bank
                    {
                        Name = "Najot Ta'lim Bank",
                        Address = "Fergana, Uzbekistan",
                        Contact = "+998 90 999 99 99",
                        CreatedAt = DateTime.Now
                    });
                    db.SaveChanges();
                }
            }

            // Servislarni olish
            using var mainScope = serviceProvider.CreateScope();
            var bankManager = mainScope.ServiceProvider.GetRequiredService<IBankManager>();
            var cardManager = mainScope.ServiceProvider.GetRequiredService<ICardManager>();
            var accountManager = mainScope.ServiceProvider.GetRequiredService<IAccountManager>();

            // Tilni tanlash
            ChangeLanguage();

            while (true)
            {
                Console.Clear();
                Console.WriteLine(rm.GetString("WelcomeMessage"));
                Console.WriteLine("1. " + rm.GetString("MainMenuRegister"));
                Console.WriteLine("2. " + rm.GetString("MainMenuLogin"));
                Console.WriteLine("3. " + rm.GetString("MainMenuBankInfo"));
                Console.WriteLine("4. " + rm.GetString("MainMenuClearScreen"));
                Console.WriteLine("0. Til/Language/Язык");
                Console.WriteLine("-. " + rm.GetString("MainMenuExit"));

                ConsoleKeyInfo choice = Console.ReadKey();

                if (choice.KeyChar == '1')
                {
                    Console.Clear();
                    bankManager.Register();
                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                    Console.ReadKey();
                }
                else if (choice.KeyChar == '2')
                {
                    Console.Clear();
                    User? user = bankManager.Login();
                    if (user == null)
                    {
                        Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                        Console.ReadKey();
                        continue;
                    }

                    while (true)
                    {
                        Console.Clear();
                        Console.WriteLine($"{rm.GetString("WelcomeMessage")}, {user.FullName}!");
                        Console.WriteLine(rm.GetString("SelectCategory") + ":");
                        Console.WriteLine("1. " + rm.GetString("AccountSettings"));
                        Console.WriteLine("2. " + rm.GetString("CardSettings"));
                        Console.WriteLine("0. Til/Language/Язык");
                        Console.WriteLine("-. " + rm.GetString("Logout"));
                        ConsoleKeyInfo categoryChoice = Console.ReadKey();

                        if (categoryChoice.KeyChar == '1')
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
                                    Console.WriteLine($"{rm.GetString("AccountCreated")}: {user.CreatedAt:yyyy-MM-dd HH:mm}");
                                    Console.WriteLine($"{rm.GetString("LastLogin")}: {user.LastLogin:yyyy-MM-dd HH:mm}");
                                    Console.WriteLine($"{rm.GetString("CardsCount")}: {user.Cards.Count}");
                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                                else if (accChoice.KeyChar == '2')
                                {
                                    Console.Clear();
                                    Console.Write(rm.GetString("EnterNewFullName") + ": ");
                                    string newFullName = Console.ReadLine() ?? "";
                                    accountManager.ChangeFullName(user, newFullName);
                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                                else if (accChoice.KeyChar == '3')
                                {
                                    Console.Clear();
                                    Console.Write(rm.GetString("EnterOldPhoneNumber") + ": ");
                                    string oldPhone = Console.ReadLine() ?? "";
                                    Console.Write(rm.GetString("EnterNewPhoneNumber") + ": ");
                                    string newPhone = Console.ReadLine() ?? "";
                                    accountManager.ChangePhone(user, oldPhone, newPhone);
                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                                else if (accChoice.KeyChar == '4')
                                {
                                    Console.Clear();
                                    Console.Write(rm.GetString("EnterOldPassword") + ": ");
                                    string oldPass = Console.ReadLine() ?? "";
                                    Console.Write(rm.GetString("EnterNewPassword") + ": ");
                                    string newPass = Console.ReadLine() ?? "";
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
                        else if (categoryChoice.KeyChar == '2')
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
                                    Console.Write(rm.GetString("EnteCardNumber") + ": ");
                                    string cardNumber = Console.ReadLine() ?? "";
                                    Console.Write(rm.GetString("EnteCardPin") + ": ");
                                    string pin = Console.ReadLine() ?? "";
                                    bankManager.BlockCard(user, cardNumber, pin);
                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                                else if (cardChoice.KeyChar == '3')
                                {
                                    Console.Clear();
                                    Console.Write(rm.GetString("EnteCardNumber") + ": ");
                                    string cardNumber = Console.ReadLine() ?? "";
                                    Console.Write(rm.GetString("EnteCardPin") + ": ");
                                    string pin = Console.ReadLine() ?? "";
                                    bankManager.UnblockCard(user, cardNumber, pin);
                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                                else if (cardChoice.KeyChar == '4')
                                {
                                    Console.Clear();
                                    Console.Write(rm.GetString("EnteCardNumber") + ": ");
                                    string cardNumber = Console.ReadLine() ?? "";
                                    Console.Write(rm.GetString("EnteCurrentCardPin") + ": ");
                                    string pin = Console.ReadLine() ?? "";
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
                                    Console.Write(rm.GetString("EnteCardNumber") + ": ");
                                    string cardNumber = Console.ReadLine() ?? "";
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
                                    Console.Write(rm.GetString("EnteCardNumber") + ": ");
                                    string cardNumber = Console.ReadLine() ?? "";
                                    Console.Write(rm.GetString("EnterAmount") + ": ");
                                    if (double.TryParse(Console.ReadLine(), out double amount))
                                    {
                                        bankManager.Deposit(user, cardNumber, amount);
                                    }
                                    else
                                    {
                                        Console.WriteLine(rm.GetString("InvalidAmount") + ".");
                                    }
                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
                                }
                                else if (cardChoice.KeyChar == '9')
                                {
                                    Console.Clear();
                                    Console.Write(rm.GetString("EnteCardNumber") + ": ");
                                    string cardNumber = Console.ReadLine() ?? "";
                                    Console.Write(rm.GetString("EnteCardPin") + ": ");
                                    string pin = Console.ReadLine() ?? "";
                                    Console.Write(rm.GetString("EnterAmount") + ": ");
                                    if (double.TryParse(Console.ReadLine(), out double amount))
                                    {
                                        bankManager.Withdraw(user, cardNumber, pin, amount);
                                    }
                                    else
                                    {
                                        Console.WriteLine(rm.GetString("InvalidAmount") + ".");
                                    }
                                    Console.WriteLine(rm.GetString("PressAnyKey") + "...");
                                    Console.ReadKey();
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
                    Console.Clear();
                    Console.WriteLine("Xayr! Dasturdan chiqildi.");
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
