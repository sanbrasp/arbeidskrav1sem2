using Arbeidskrav1_Sem2.Enums;
using Arbeidskrav1_Sem2.LibraryAndMedia;
using Arbeidskrav1_Sem2.Users;
using Arbeidskrav1_Sem2.Helpers;

namespace Arbeidskrav1_Sem2.UI;

public static class MenuActions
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
        Console.Clear();

        var users = library.UserRegistry;
        Console.WriteLine("== Available Users ==");
        for (int i = 0; i < users.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {users[i].Name} ({users[i].GetType().Name})");
        }
        int choice = InputHelpers.ReadInt("== Choose user: ==\n") - 1;
        User selectedUser = users[choice];

        var availableMedia = library.MediaRegistry
            .Where(m => !m.IsBorrowed)
            .ToList();
        
        Console.WriteLine("== Media Available To Borrow ==");
        if (availableMedia.Count == 0)
        {
            Console.WriteLine("No media available to borrow at this time.");
            Pause();
            return;
        }
        
        for (int i = 0; i < availableMedia.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {availableMedia[i].Title} ({availableMedia[i].GetType().Name})");
        }
        int mediaChoice = InputHelpers.ReadInt("== Choose media: ==\n") - 1;
        Media selectedMedia = availableMedia[mediaChoice];

        string mediaId = selectedMedia.MediaID;
        string userId = selectedUser.UserID;
        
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
        Console.Clear();

        var users = library.UserRegistry;
        Console.WriteLine("== Available Users ==");
        for (int i = 0; i < users.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {users[i].Name} ({users[i].GetType().Name})");
        }
        int choice = InputHelpers.ReadInt("== Choose user: ==\n") - 1;
        User selectedUser = users[choice];
        
        string userId = selectedUser.UserID;
        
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
        Console.Clear();

        var users = library.UserRegistry;
        Console.WriteLine("== Available Users ==");
        for (int i = 0; i < users.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {users[i].Name} ({users[i].GetType().Name})");
        }
        int choice = InputHelpers.ReadInt("== Choose user: ==\n") - 1;
        User selectedUser = users[choice];

        var borrowedMedia = selectedUser.BorrowedMedia;
        
        if (borrowedMedia.Count == 0)
        {
            Console.WriteLine($"{selectedUser.Name} is currently not borrowing any media.");
            Pause();
            return;
        }
        Console.WriteLine($"== {selectedUser.Name}'s Borrowed Media ==");
        for (int i = 0; i < borrowedMedia.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {borrowedMedia[i].Title} ({borrowedMedia[i].GetType().Name})");
        }
        int mediaChoice = InputHelpers.ReadInt("== Choose media to return: ==\n") - 1;
        Media selectedMedia = borrowedMedia[mediaChoice];

        string mediaId = selectedMedia.MediaID;
        string userId = selectedUser.UserID;
        
        library.ReturnMedia(mediaId, userId);
        
        Pause();
    }

    /// <summary>
    /// Allows the use of add media with choices
    /// in the menu system
    /// </summary>
    /// <param name="library"></param>
    /// <param name="actor"></param>
    public static void AddNewMediaMenu(Library library, User actor)
    {
        Console.Clear();
        
        // Confirm which user is attempting to use the method
        Console.WriteLine("== Are you a Member or an Employee? ==");
        Console.WriteLine("1. Member");
        Console.WriteLine("2. Employee");
        Console.Write("Choice: ");
        string? actorChoice = Console.ReadLine() ?? string.Empty;

        if (actorChoice is not ("1" or "2"))
        {
            Console.WriteLine("Invalid user type.");
            Pause();
            return;
        }
        // If the actor is Member, do not allow to progress
        if (actorChoice == "1")
        {
            Console.WriteLine("Only employees are allowed to add new media.");
            Pause();
            return;
        }
        // Sanity check: Is actor an Employee?
        if (actor is not Employee)
        {
            Console.WriteLine("Permission mismatch: Only employees can add new media.");
            Pause();
            return;
        }

        Console.WriteLine("== Choose Media Type ==");
        Console.WriteLine("1. Book");
        Console.WriteLine("2. Audio Book");
        Console.WriteLine("3. Ebook");
        Console.WriteLine("4. Journal");
        Console.Write("Choice: ");
        string? choice = Console.ReadLine() ?? string.Empty;

        if (choice is not ("1" or "2" or "3" or "4"))
        {
            Console.WriteLine("Invalid media type.");
            Pause();
            return;
        }

        Media media = choice switch
        {
            "1" => CreateBook(),
            "2" => CreateAudioBook(),
            "3" => CreateEbook(),
            "4" => CreateJournal()
        };
        
        library.AddNewMedia(actor, media);
        Pause();
    }

    /// <summary>
    /// Tuple for getting
    /// shared fields for media
    /// </summary>
    /// <returns></returns>
    private static (string title, string author, int yearpublished) GetCommonMediaFields()
    {
        Console.WriteLine("Enter title: ");
        string? title = Console.ReadLine() ?? "";

        Console.WriteLine("Enter author: ");
        string? author = Console.ReadLine() ?? "";
        
        int yearpublished = InputHelpers.ReadInt("Enter year published: ");
        
        return (title, author, yearpublished);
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
        Console.Clear();

        // Confirm which user is attempting to use the method
        Console.WriteLine("== Are you a Member or an Employee? ==");
        Console.WriteLine("1. Member");
        Console.WriteLine("2. Employee");
        Console.Write("Choice: ");
        string? actorChoice = Console.ReadLine() ?? string.Empty;

        if (actorChoice is not ("1" or "2"))
        {
            Console.WriteLine("Invalid user type.");
            Pause();
            return;
        }
        // If the actor is Member, do not allow to progress
        if (actorChoice == "1")
        {
            Console.WriteLine("Only employees are allowed to add new users.");
            Pause();
            return;
        }
        // Sanity check: Is actor an Employee?
        if (actor is not Employee)
        {
            Console.WriteLine("Permission mismatch: Only employees can add new users.");
            Pause();
            return;
        }

        Console.WriteLine("== Register New User ==");

        Console.WriteLine("== Choose New User Type: ==");
        Console.WriteLine("1. Member");
        Console.WriteLine("2. Employee");
        Console.Write("Choice: ");
        string newUserChoice = Console.ReadLine() ?? string.Empty;

        if (newUserChoice is not ("1" or "2"))
        {
            Console.WriteLine("Invalid user type.");
            Pause();
            return;
        }
        
        string name = InputHelpers.ReadRequiredString("Enter user's full name: ");
        
        string email = InputHelpers.ReadRequiredString("Enter user's email: ");
        
        // string typeInput = InputHelpers.ReadRequiredString("Enter user's type (1 = Member, 2 = Employee): ");

        UserType type = newUserChoice == "2" ? UserType.Employee : UserType.Member;
        
        library.AddNewUser(actor, name, email, type);
        
        Pause();
    }
    
    // =====================================================
    // Helpers for the helpers to implement menu in the menu
    // =====================================================
    
    /// <summary>
    /// Internal helper mehod:
    /// Facilitates the creation of a Book object.
    /// </summary>
    /// <returns></returns>
    private static Book CreateBook()
    {
        var (title, author, yearpublished) = GetCommonMediaFields();
        
        int pages = InputHelpers.ReadInt("Enter number of pages: ");
        
        return new Book(title, author, pages, yearpublished);
    }

    /// <summary>
    /// Internal helper method:
    /// Facilitates the creation of an Audiobook object.
    /// </summary>
    /// <returns></returns>
    private static AudioBook CreateAudioBook()
    {
        var (title, author, yearpublished) = GetCommonMediaFields();

        double duration = InputHelpers.ReadDouble("Enter duration time: ");
        
        return new AudioBook(title, author, yearpublished, duration);
    }

    /// <summary>
    /// Internal helper method:
    /// Facilitates the creation of an EBook object.
    /// </summary>
    /// <returns></returns>
    private static EBook CreateEbook()
    {
        var (title, author, yearpublished) = GetCommonMediaFields();
        
        double filesize = InputHelpers.ReadDouble("Enter filesize in MB: ");
        
        return new EBook(title, author, yearpublished, filesize);
    }

    /// <summary>
    /// Internal helper method:
    /// Facilitates the creation of a Journal object.
    /// </summary>
    /// <returns></returns>
    private static Journal CreateJournal()
    {
        var (title, author, yearpublished) = GetCommonMediaFields();
        
        int issue = InputHelpers.ReadInt("Enter issue number: ");

        Console.WriteLine("Enter month: ");
        string month = Console.ReadLine() ?? "";
        
        return new Journal(title, author, issue, month, yearpublished);
    }
}