using Arbeidskrav1_Sem2.Enums;
using Arbeidskrav1_Sem2.LibraryAndMedia;
using Arbeidskrav1_Sem2.Users;

namespace Arbeidskrav1_Sem2.Helpers;

public class TaskSpecificHelpers
{
    public static void Pause()
    {
        Console.WriteLine("\nPress Enter to return to the menu");
        Console.ReadLine();
    }
    
    /// <summary>
    /// Helper method:
    /// Allows using borrow media in
    /// the switch menu system
    /// </summary>
    /// <param name="library"></param>
    public static void BorrowMediaMenu(Library library)
    {
        Console.WriteLine("Enter media ID: ");
        string? mediaId = Console.ReadLine() ?? "";

        Console.WriteLine("Enter userID: ");
        string? userId = Console.ReadLine() ?? "";
        
        library.BorrowMedia(mediaId, userId);

        Pause();
    }

    /// <summary>
    /// Helper method:
    /// Allows showing user loans in
    /// the switch menu system
    /// </summary>
    /// <param name="library"></param>
    public static void ShowUserLoansMenu(Library library)
    {
        Console.WriteLine("Enter user ID: ");
        string? userId = Console.ReadLine() ?? "";
        
        library.ShowUserLoans(userId);
        
        Pause();
    }

    /// <summary>
    /// Helper method:
    /// Allows using return media
    /// in the menu system
    /// </summary>
    /// <param name="library"></param>
    public static void ReturnMediaMenu(Library library)
    {
        Console.WriteLine("Enter user ID: ");
        string? userId = Console.ReadLine() ?? "";

        Console.WriteLine("Enter media ID: ");
        string? mediaId = Console.ReadLine() ?? "";
        
        library.ReturnMedia(mediaId, userId);
        
        Pause();
    }

    /// <summary>
    /// Helper method:
    /// Allows the use of add media with choices
    /// in the menu system
    /// </summary>
    /// <param name="library"></param>
    public static void AddNewMediaMenu(Library library, User actor)
    {
        Console.WriteLine("== Choose Media Type ==");
        Console.WriteLine("1. Book");
        Console.WriteLine("2. Audio Book");
        Console.WriteLine("3. Ebook");
        Console.WriteLine("4. Journal");
        Console.WriteLine("Choice: ");
        string? choice = Console.ReadLine() ?? "";

        Media media = choice switch
        {
            "1" => CreateBook(),
            "2" => CreateAudioBook(),
            "3" => CreateEbook(),
            "4" => CreateJournal(),
            _ => null
        };
        if (media == null)
        {
            Console.WriteLine("Invalid media type.");
            Pause();
            return;
        }
        library.AddNewMedia(actor, media);
        Pause();
    }

    /// <summary>
    /// Helper tuple for getting
    /// shared fields for media
    /// </summary>
    /// <returns></returns>
    private static (string title, string author, int year) GetCommonMediaFields()
    {
        Console.WriteLine("Enter title: ");
        string? title = Console.ReadLine() ?? "";

        Console.WriteLine("Enter author: ");
        string? author = Console.ReadLine() ?? "";
        
        Console.WriteLine("Enter year published: ");
        int year = int.Parse(Console.ReadLine() ?? "0");
        
        return (title, author, year);
    }

    /// <summary>
    /// Helper method:
    /// Allows for the use of add user
    /// in the menu system
    /// </summary>
    /// <param name="library"></param>
    /// <param name="actor"></param>
    public static void AddNewUserMenu(Library library, User actor)
    {
        Console.WriteLine("Enter new user's full name: ");
        string? name = Console.ReadLine() ?? "";

        Console.WriteLine("Enter new user's email: ");
        string? email = Console.ReadLine() ?? "";

        Console.WriteLine("Enter new user's type (1 = Member, 2 = Employee): ");
        string? typeInput = Console.ReadLine() ?? "";

        UserType type = typeInput == "2" ? UserType.Employee : UserType.Member;
        
        library.AddNewUser(actor, name, email, type);
        
        Pause();
    }

    /// <summary>
    /// Internal helper mehod:
    /// Facilitates the creation of a Book object.
    /// </summary>
    /// <returns></returns>
    private static Book CreateBook()
    {
        var (title, author, year) = GetCommonMediaFields();

        Console.WriteLine("Enter number of pages: ");
        int pages = int.Parse(Console.ReadLine() ?? "0");
        
        return new Book(title, author, pages, year);
    }

    /// <summary>
    /// Internal helper method:
    /// Facilitates the creation of an Audiobook object.
    /// </summary>
    /// <returns></returns>
    private static AudioBook CreateAudioBook()
    {
        var (title, author, year) = GetCommonMediaFields();

        Console.WriteLine("Enter duration time: ");
        double duration = double.Parse(Console.ReadLine() ?? "0.0");
        
        return new AudioBook(title, author, year, duration);
    }

    /// <summary>
    /// Internal helper method:
    /// Facilitates the creation of an EBook object.
    /// </summary>
    /// <returns></returns>
    private static EBook CreateEbook()
    {
        var (title, author, year) = GetCommonMediaFields();

        Console.WriteLine("Enter filesize in MB: ");
        double filesize = double.Parse(Console.ReadLine() ?? "0.0");
        
        return new EBook(title, author, year, filesize);
    }

    /// <summary>
    /// Internal helper method:
    /// Facilitates the creation of a Journal object.
    /// </summary>
    /// <returns></returns>
    private static Journal CreateJournal()
    {
        var (title, author, year) = GetCommonMediaFields();

        Console.WriteLine("Enter issue number: ");
        int issue = int.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine("Enter month: ");
        string month = Console.ReadLine() ?? "";
        
        return new Journal(title, author, issue, month, year);
    }
}