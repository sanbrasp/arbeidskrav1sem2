using Arbeidskrav1_Sem2.Enums;
using Arbeidskrav1_Sem2.LibraryAndMedia;
using Arbeidskrav1_Sem2.Users;
using Arbeidskrav1_Sem2.Helpers;

namespace Arbeidskrav1_Sem2.UI;

/// <summary>
/// Static class holding methods for
/// handling menu actions.
/// </summary>
public static class MenuActions
{
    /// <summary>
    /// Adds a pause where the user has time to read the console
    /// and press Enter to go back to menu.
    /// </summary>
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

        int choice = InputHelpers.ReadMenuChoice("== Choose user: ==\n", 1, users.Count);

        // if (choice < 0 || choice >= users.Count)
        // {
        //     Console.WriteLine("Invalid choice. Try again.");
        //     return;
        // }
        
        User selectedUser = users[choice - 1];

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

        string mediaId = selectedMedia.MediaId;
        string userId = selectedUser.UserId;
        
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
        
        string userId = selectedUser.UserId;
        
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

        // Show all users:
        var users = library.UserRegistry;
        Console.WriteLine("== Available Users ==");
        for (int i = 0; i < users.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {users[i].Name} ({users[i].GetType().Name})");
        }
        int choice = InputHelpers.ReadMenuChoice("== Choose user: ==\n", 1, users.Count);
        User selectedUser = users[choice - 1];

        // Find media:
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
        int mediaChoice = InputHelpers.ReadMenuChoice("== Choose media to return: ==\n", 1, borrowedMedia.Count);
        Media selectedMedia = borrowedMedia[mediaChoice - 1];

        string mediaId = selectedMedia.MediaId;
        string userId = selectedUser.UserId;
        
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
        int actorChoice = InputHelpers.ReadMenuChoice("Choice: ", 1, 2);
    
        // If the actor is Member, do not allow to progress
        if (actorChoice == 1)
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
        int choice = InputHelpers.ReadMenuChoice("Choice; ", 1, 4);
        
        Media media = choice switch
        {
            1 => CreateBook(),
            2 => CreateAudioBook(),
            3 => CreateEbook(),
            4 => CreateJournal(),
            _ => throw new ArgumentOutOfRangeException()
        };
        
        library.AddNewMedia(actor, media);
        Pause();
    }

    /// <summary>
    /// Tuple for getting
    /// shared fields for media.
    /// Input validation.
    /// </summary>
    /// <returns></returns>
    private static (string title, string author, int yearpublished) GetCommonMediaFields()
    {
        string title;
        do
        {
            Console.WriteLine("Enter title: ");
            title = (Console.ReadLine() ?? "").Trim();
            
            if (string.IsNullOrWhiteSpace(title))
                Console.WriteLine("'Title' cannot be empty.");
            
        } while (string.IsNullOrWhiteSpace(title));

        string author;
        do
        {
            Console.WriteLine("Enter author: ");
            author = (Console.ReadLine() ?? "").Trim();
            
            if (string.IsNullOrWhiteSpace(author))
                Console.WriteLine("'Author' cannot be empty.");
            
        } while (string.IsNullOrWhiteSpace(author));

        int yearpublished;
        int currentYear = DateTime.Now.Year;
        do
        {
            yearpublished = InputHelpers.ReadInt("Enter year published: ");
            
            if (yearpublished < 1880 || yearpublished > currentYear)
                Console.WriteLine($"Year must be between 1880 and {currentYear}.");
            
        } while (yearpublished < 1880 || yearpublished > currentYear);
        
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
        int actorChoice = InputHelpers.ReadMenuChoice("Choice: ", 1, 2);
        
        // If the actor is Member, do not allow to progress
        if (actorChoice == 1)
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
        int newUserChoice = InputHelpers.ReadMenuChoice("Choice: ", 1, 2);
        
        string name = InputHelpers.ReadRequiredString("Enter user's full name: ");
        
        string email = InputHelpers.ReadEmailAddress("Enter user's email: ");
        
        UserType type = newUserChoice == 2 ? UserType.Employee : UserType.Member;
        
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
        
        int month = InputHelpers.ReadMonth("Enter month: (1 - 12)");
        
        return new Journal(title, author, issue, month, yearpublished);
    }
}