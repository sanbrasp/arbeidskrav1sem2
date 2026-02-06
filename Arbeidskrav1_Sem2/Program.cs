using Arbeidskrav1_Sem2.Enums;
using Arbeidskrav1_Sem2.Users;
using Arbeidskrav1_Sem2.LibraryAndMedia;

namespace Arbeidskrav1_Sem2;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Testing classes and methods:");
        // Library object:
        Library library = new Library();
        
        // User.Employee object employee1:
        Employee employee1 = new Employee("Petrus Petrunellus", "petrusp@library.com");
        
        // Media objects:
        Book book1 = new Book("Hubububu", "Tarzan", 222, 2007);
        AudioBook audiobook1 = new AudioBook("Cuphead", "Someone", 2021, 05.46);

        Console.WriteLine("=== Adding Media to Library ===");
        library.AddNewMedia(book1, employee1);
        library.AddNewMedia(audiobook1, employee1);
        Console.WriteLine();

        Console.WriteLine("=== Registering Users ===");
        library.AddNewUser(employee1, "Petrus Petrunellus", "petrusp@library.com", UserType.Employee);
        library.AddNewUser(employee1, "Francesca Lowell", "franlow@library.com", UserType.Employee);
        library.AddNewUser(employee1, "Billy Jamesson", "billy@jamesson.com", UserType.Member);
        library.AddNewUser(employee1, "Todd Neill Usher", "toddnush@email.com", UserType.Member);
        library.AddNewUser(employee1, "Bob Hanks", "bobhanks@email.com", UserType.Member);
        Console.WriteLine();
        
        Console.WriteLine("=== Show list of registered users ===");
        library.ShowUsers();
        Console.WriteLine();
        
        Console.WriteLine("=== Show list of available media ===");
        library.ShowAvailableMedia();
        Console.WriteLine();

        Console.WriteLine("=== Getting user IDs ===");
        User member1 = library.GetUserByEmail("bobhanks@email.com");
        
        string userId = member1.UserID;
        string mediaId = book1.MediaID;
        Console.WriteLine();
        Console.WriteLine("=== User Borrowing Media ===");
        library.BorrowMedia(mediaId, userId);
        Console.WriteLine();

        Console.WriteLine("=== User Returns Media ===");
        library.ReturnMedia(mediaId, userId);
        Console.WriteLine();
        
        Console.WriteLine("=== Showing User's Current Loans ===");
        library.ShowUserLoans(userId);

    }
}