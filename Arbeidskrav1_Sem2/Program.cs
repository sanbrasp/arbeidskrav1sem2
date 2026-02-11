using Arbeidskrav1_Sem2.Enums;
using Arbeidskrav1_Sem2.Users;
using Arbeidskrav1_Sem2.Helpers;
using Arbeidskrav1_Sem2.UI;
using Arbeidskrav1_Sem2.LibraryAndMedia;
using System.Globalization;

namespace Arbeidskrav1_Sem2;

class Program
{
    static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = new CultureInfo("nb-NO");
        CultureInfo.CurrentUICulture = new CultureInfo("nb-NO");
        
        Library library = new Library();
        User admin = new Employee("Sandra", "sandra@library.com");

        bool running = true;
        while (running)
        {
            Console.WriteLine("=== Library System ===");
            Console.WriteLine("1. Show available media");
            Console.WriteLine("2. Loan media");
            Console.WriteLine("3. Return media");
            Console.WriteLine("4. Show user loan history");
            Console.WriteLine("5. Add new media (employees only)");
            Console.WriteLine("6. Register new user (employees only)");
            Console.WriteLine("7. Show all registered users");
            Console.WriteLine("0. Exit program");
            
            string? choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    library.ShowAvailableMedia();
                    break;
                case "2":
                    MenuActions.BorrowMediaMenu(library);
                    break;
                case "3":
                    MenuActions.ReturnMediaMenu(library);
                    break;
                case "4":
                    MenuActions.ShowUserLoansMenu(library);
                    break;
                case "5":
                    MenuActions.AddNewMediaMenu(library, admin);
                    break;
                case "6":
                    MenuActions.AddNewUserMenu(library, admin);
                    break;
                case "7":
                    library.ShowUsers();
                    break;
                case "0":
                    running = false;
                    Console.WriteLine("Exiting program.");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
        }
    }
}