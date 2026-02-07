using Arbeidskrav1_Sem2.Enums;
using Arbeidskrav1_Sem2.Users;
using Arbeidskrav1_Sem2.Helpers;
using Arbeidskrav1_Sem2.LibraryAndMedia;

namespace Arbeidskrav1_Sem2.LibraryAndMedia;


public class Library
{
    private readonly List<Media> _mediaRegistry = new();
    private readonly List<User> _userRegistry = new();
    private readonly List<Loan> _loanRegistry = new();

    public IReadOnlyList<Media> MediaRegistry => _mediaRegistry;
    public IReadOnlyList<User> UserRegistry => _userRegistry;
    public IReadOnlyList<Loan> LoanRegistry => _loanRegistry;
    
    /// <summary>
    /// Method that allows Employee to add new
    /// media to the library.
    /// </summary>
    /// <param name="media">Type of media</param>
    /// <param name="user">Who?</param>
    public void AddNewMedia(User user, Media media)
    {
        if (user is not Employee)
            throw new Exception("Only employees can add new media to system.");
        _mediaRegistry.Add(media);
        Console.WriteLine($"=== New Media Added ===\n" +
                          $"Employee '{user.Name}' added '{media.Title}' by '{media.Author}' to library");
        
        TaskSpecificHelpers.Pause();
    }

    /// <summary>
    /// Add new user to library system
    /// </summary>
    /// <param name="actor">User doing the action</param>
    /// <param name="name">Name of new user</param>
    /// <param name="email">New user email</param>
    /// <param name="type">User type</param>
    /// <exception cref="Exception"></exception>
    public void AddNewUser(User actor, string name, string email, UserType type)
    {
        if (actor is not Employee)
            throw new Exception("Warning: Only employees can add new users.");

        User newUser = type switch
        {
            UserType.Member => new Member(name, email),
            UserType.Employee => new Employee(name, email),
            _ => throw new Exception("Invalid user type.")
        };
        _userRegistry.Add(newUser);

        Console.WriteLine("=== New User Created ===");
        Console.WriteLine($"{actor.Name} Added new user:\n" +
                          $"User type: {type}\n" +
                          $"Name: '{newUser.Name}'\n" +
                          $"Email: '{newUser.Email}'");
        
        TaskSpecificHelpers.Pause();
    }

    /// <summary>
    /// Checks if user can borrow more media
    /// Sets status of media to borrowed if the above is true.
    /// </summary>
    /// <param name="mediaId"></param>
    /// <param name="userId"></param>
    public void BorrowMedia(string mediaId, string userId)
    {
        // check if user can borrow
        // update status for book
        // Find the user:
        User user = _userRegistry.FirstOrDefault(u => u.UserID == userId);
        if (user == null)
        {
            Console.WriteLine("User not found.");
            return;
        }
        // Find the media:
        Media media = _mediaRegistry.FirstOrDefault(m => m.MediaID == mediaId);
        if (media == null)
        {
            Console.WriteLine("Media not found.");
            return;
        }
        // Check if already borrowed:
        if (media.IsBorrowed)
        {
            Console.WriteLine("Media is already borrowed and is unavailable.");
            return;
        }
        // Borrowing rules:
        if (user is Member && user.BorrowedMedia.Count >= 5)
        {
            Console.WriteLine("Member cannot borrow more than 5 items.");
            return;
        }
        if (user is Employee && user.BorrowedMedia.Count >= 10)
        {
            Console.WriteLine("Employee cannot borrow more than 10 items.");
            return;
        }
        // Borrow logic:
        media.MarkAsBorrowed();
        user.Borrow(media);
        Console.WriteLine("=== Media Successfully Borrowed ===");
        Console.WriteLine($"{user.Name} borrowed '{media.Title}'");
        
        TaskSpecificHelpers.Pause();
    }

    /// <summary>
    /// Returns media to the library.
    /// Sets media status to returned/available.
    /// </summary>
    /// <param name="mediaid"></param>
    /// <param name="userid"></param>
    public void ReturnMedia(string mediaid, string userid)
    {
        // mark media as returned
        // update status for member's loan list
        // Find the user:
        User user = _userRegistry.FirstOrDefault(u => u.UserID == userid);
        if (user == null)
        {
            Console.WriteLine("User not found.");
            return;
        }
        // Find the media:
        Media media = _mediaRegistry.FirstOrDefault(m => m.MediaID == mediaid);
        if (media == null)
        {
            Console.WriteLine("Media not found.");
            return;
        }
        // Check if media is NOT borrowed (!IsBorrowed):
        if (!media.IsBorrowed)
        {
            Console.WriteLine("Media is not currently borrowed.");
            return;
        }
        // Check if user has the media in their borrowed list:
        if (!user.BorrowedMedia.Contains(media))
        {
            Console.WriteLine($"{user.Name} is not borrowing '{media.Title}'");
            return;
        }
        // Return the media:
        media.MarkAsReturned();
        user.Return(media);

        Console.WriteLine("=== Media Successfully Returned ===");
        Console.WriteLine($"{user.Name} returned:\n" +
                          $"{media.ShowInfo()}\n");
        
        TaskSpecificHelpers.Pause();
    }

    /// <summary>
    /// Shows all available media registered
    /// in the library system
    /// </summary>
    public void ShowAvailableMedia()
    {
        Console.WriteLine("=== Available Media ===");
        foreach (var m in MediaRegistry.Where(m => !m.IsBorrowed))
        {
            Console.WriteLine($"Title: '{m.Title}'\n" +
                              $"Author: {m.Author}\n" +
                              $"Type: {m.GetType().Name}\n");
        }

        TaskSpecificHelpers.Pause();
    }
    
    /// <summary>
    /// Show active loans for user
    /// </summary>
    /// <param name="userid"></param>
    public void ShowUserLoans(string userid)
    {
        // Show user's active loans with return date
        // Find user:
        User user = _userRegistry.FirstOrDefault(u => u.UserID == userid);
        if (user == null)
        {
            Console.WriteLine("User not found.");
        }

        if (user.BorrowedMedia.Count <= 0)
        {
            Console.WriteLine($"{user.Name} is currently not borrowing any media.");
        }

        Console.WriteLine($"=== User's Borrowed Media ===");
        foreach (var m in user.BorrowedMedia)
        {
            Console.WriteLine($"Title: '{m.Title}'");
        }
        TaskSpecificHelpers.Pause();
    }
    
    /// <summary>
    /// Shows all registered users
    /// </summary>
    // Might not be needed, keeping for testing purposes
    public void ShowUsers()
    {
        Console.WriteLine("=== Registered users ===");
        foreach (var u in UserRegistry)
        {
            Console.WriteLine($"Name: {u.Name}\n" +
                              $"Email: ({u.Email})\n" +
                              $"User type: {u.GetType().Name}\n" +
                              $"User ID: {u.UserID}");
        }

        TaskSpecificHelpers.Pause();
    }

    // public List<User> SearchUsersByName(string name)
    // {
    //     string search = name.ToLower();
    //     
    //     return UserRegistry
    //         .Where(u => u.Name.ToLower().Contains(search))
    //         .ToList();
    // }
}