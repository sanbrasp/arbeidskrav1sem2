using Arbeidskrav1_Sem2.Enums;
using Arbeidskrav1_Sem2.Users;
using Arbeidskrav1_Sem2.LibraryAndMedia;
using System.Globalization;

namespace Arbeidskrav1_Sem2;

class Program
{
    static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = new CultureInfo("nb-NO");
        CultureInfo.CurrentUICulture = new CultureInfo("nb-NO");
        
        Media duneBook = new Book("Dune", "Frank Herbert", 456, 1965);

        User sandra = new Employee("Sandra", "sandra@library.com");

        Loan loan = new Loan(sandra, duneBook);
        
        loan.Media.MarkAsBorrowed();

        Console.WriteLine($"Loan created: {loan.Media.Title}\n" +
                          $"Borrower: {loan.User.Name}\n" +
                          $"Return by: {loan.ExpectedReturnDate}");

        bool overdue = loan.IsOverdue();
        Console.WriteLine($"Overdue: {overdue}");
        
        loan.Media.MarkAsReturned();
        
        Library library = new Library();
        library.AddNewMedia(sandra, duneBook);
        library.AddNewUser(sandra, "Bob Bobbins", "bob@member.com", UserType.Member);
        Console.WriteLine();
    }
}