using Arbeidskrav1_Sem2.Enums;
using Arbeidskrav1_Sem2.Users;
using Arbeidskrav1_Sem2.UI;

namespace Arbeidskrav1_Sem2.LibraryAndMedia;


public class Library
{
    private readonly List<Media> _mediaRegistry;
    private readonly List<User> _userRegistry;
    private readonly List<Loan> _loanRegistry;

    /// <summary>
    /// Gets the list of all media registered in the library.
    /// </summary>
    public IReadOnlyList<Media> MediaRegistry => _mediaRegistry;
    /// <summary>
    /// Gets the list of all users registered in the library.
    /// </summary>
    public IReadOnlyList<User> UserRegistry => _userRegistry;
    /// <summary>
    /// Gets the list of all loan records in the library.
    /// </summary>
    public IReadOnlyList<Loan> LoanRegistry => _loanRegistry;

    // Added constructor for implementation of file I/O:
    /// <summary>
    /// Initializes the library by loading users, media and loans from JSON files
    /// and restoring all object references.
    /// </summary>
    /// <exception cref="Exception"></exception>
    public Library()
    {
        _mediaRegistry = Storage.Storage.LoadMedia();
        _userRegistry = Storage.Storage.LoadUsers();
        _loanRegistry = Storage.Storage.LoadLoans();
        
        // Fix references so the data loads correctly:
        foreach (var loan in LoanRegistry)
        {
            // Reconnect user reference:
            loan.User = UserRegistry
                .FirstOrDefault(u => u.UserId == loan.UserId)
            ?? throw new Exception($"User not found for loan: {loan.LoanId}");
            
            // Reconnect media reference:
            loan.Media = MediaRegistry
                 .FirstOrDefault(m => m.MediaId == loan.MediaId)
             ?? throw new Exception($"Media not found for loan: {loan.LoanId}");
            
            // Restore borrow status for active loans:
            if (loan.ReturnDate == null)
            {
                loan.Media.MarkAsBorrowed();

                if (!loan.User.BorrowedMedia.Contains(loan.Media))
                {
                    loan.User.Borrow(loan.Media);
                }
            }
        }
        foreach (var user in UserRegistry)
        {
            user.RestoreBorrowedMediaReferences(_mediaRegistry);
        }
    }
    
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
        // Save updated state for file I/O:
        Storage.Storage.SaveMedia(_mediaRegistry);
        Console.WriteLine($"=== New Media Added ===\n" +
                          $"Employee '{user.Name}' added '{media.Title}' by '{media.Author}' to library");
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
        // Save updated state for file I/O:
        Storage.Storage.SaveUsers(_userRegistry);

        Console.WriteLine("=== New User Created ===");
        Console.WriteLine($"{actor.Name} added a new user:\n" +
                          $"User type: {type}\n" +
                          $"Name: '{newUser.Name}'\n" +
                          $"Email: '{newUser.Email}'\n" +
                          $"User ID: {newUser.UserId}");
    }

    /// <summary>
    /// Checks if user can borrow more media
    /// Sets status of media to borrowed if the above is true.
    /// </summary>
    /// <param name="mediaId"></param>
    /// <param name="userId"></param>
    public void BorrowMedia(string mediaId, string userId)
    {
        // Find the user:
        User? user = _userRegistry.FirstOrDefault(u => u.UserId == userId);
        if (user == null)
        {
            Console.WriteLine("User not found.");
            return;
        }
        // Find the media:
        Media? media = _mediaRegistry.FirstOrDefault(m => m.MediaId == mediaId);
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
        if (!user.CanBorrowMedia())
        {
            Console.WriteLine($"{user.Name} cannot borrow more items.");
            return;
        }
        
        // Create a Loan object:
        Loan loan = new Loan(user, media);
        
        // Borrow logic:
        media.MarkAsBorrowed();
        user.Borrow(media);
        _loanRegistry.Add(loan);
        
        // Save updated state for file I/O:
        Storage.Storage.SaveUsers(_userRegistry);
        Storage.Storage.SaveMedia(_mediaRegistry);
        Storage.Storage.SaveLoans(_loanRegistry);
        Console.WriteLine("=== Media Successfully Borrowed ===");
        Console.WriteLine($"{user.Name} borrowed:\n" +
                          $"{media.ShowInfo()}");
    }

    /// <summary>
    /// Returns media to the library.
    /// Sets media status to returned/available.
    /// </summary>
    /// <param name="mediaid"></param>
    /// <param name="userid"></param>
    public void ReturnMedia(string mediaid, string userid)
    {
        // Find the user:
        User? user = _userRegistry.FirstOrDefault(u => u.UserId == userid);
        if (user == null)
        {
            Console.WriteLine("User not found.");
            return;
        }
        // Find the media:
        Media? media = _mediaRegistry.FirstOrDefault(m => m.MediaId == mediaid);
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
        // Find active loan:
        Loan? loan = _loanRegistry
            .FirstOrDefault(l => l.User.UserId == user.UserId
                                 && l.Media.MediaId == media.MediaId
                                 && l.ReturnDate == null);
        if (loan == null)
        {
            Console.WriteLine($"{user.Name} is not borrowing ''{media.Title}.");
            return;
        }
        
        // Return the media:
        media.MarkAsReturned();
        user.Return(media);
        loan.SetReturnDate();
        
        // Save updated state for file I/O:
        Storage.Storage.SaveUsers(_userRegistry);
        Storage.Storage.SaveMedia(_mediaRegistry);
        Storage.Storage.SaveLoans(_loanRegistry);

        Console.WriteLine("=== Media Successfully Returned ===");
        Console.WriteLine($"{user.Name} returned:\n" +
                          $"{media.ShowInfo()}\n");
    }

    /// <summary>
    /// Shows all available media registered
    /// in the library system
    /// </summary>
    public void ShowAvailableMedia()
    {
        Console.Clear();
        
        Console.WriteLine("=== Available Media ===");
        var available = MediaRegistry.Where(m => !m.IsBorrowed).ToList();
        
        if (available.Count == 0)
        {
            Console.WriteLine("No media available at this time.");
            return;
        }
        else
        {
            foreach (var m in available)
            {
                Console.WriteLine($"--------------------\n" +
                                  $"Title: '{m.Title}'\n" +
                                  $"Author: {m.Author}\n" +
                                  $"Type: {m.GetType().Name}\n" +
                                  $"Media ID: {m.MediaId}\n" +
                                  $"Loan Days: {m.LoanPeriodDays}\n" +
                                  $"--------------------\n");
            }
        }
        
        MenuActions.Pause();
    }
    
    /// <summary>
    /// Show active loans for user
    /// </summary>
    /// <param name="userid"></param>
    public void ShowUserLoans(string userid)
    {
        Console.Clear();
        
        // Find user:
        User? user = _userRegistry.FirstOrDefault(u => u.UserId == userid);
        if (user == null)
        {
            Console.WriteLine("User not found.");
            return;
        }
        Console.WriteLine($"=== User {user.Name}'s Loan History ===");
        // Check if user's BorrowedMedia.Count is empty.
        if (user.BorrowedMedia.Count == 0)
        {
            Console.WriteLine($"{user.Name} is currently not borrowing any media.");
        }
        
        // Find loan history for user:
        var loans = _loanRegistry
            .Where(l => l.User.UserId == user.UserId)
            .OrderBy(l => l.ReturnDate != null)
            .ThenByDescending(l => l.IsOverdue())
            .ThenBy(l=> l.ExpectedReturnDate)
            .ToList();

        if (loans.Count == 0)
        {
            Console.WriteLine("User has no loan history.");
            return;
        }

        foreach (var loan in loans)
        {
            Console.WriteLine();
            Console.WriteLine($"Title: {loan.Media.Title}\n" +
                              $"Loaned at: {loan.LoanDate:d}\n" +
                              $"Due date: {loan.ExpectedReturnDate:d}");

            if (loan.ReturnDate != null)
            {
                Console.WriteLine($"Status: Returned\n" +
                                  $"Returned at: {loan.ReturnDate:d}");
                continue;
            }

            if (loan.IsOverdue())
            {
                Console.WriteLine($"Status: Overdue\n" +
                                  $"Due date: {loan.ExpectedReturnDate}\n" +
                                  $"Today's date: {DateTime.Now:d}");
                continue;
            }
            // For active loans that are not overdue:
            int daysLeft = (loan.ExpectedReturnDate - DateTime.Now).Days;
            Console.WriteLine($"Status: Active\n" +
                              $"Days remaining: {daysLeft} days");
        }
    }
    
    /// <summary>
    /// Shows all registered users
    /// </summary>
    // Might not be needed, keeping for testing purposes
    public void ShowUsers()
    {
        Console.Clear();

        Console.WriteLine("=== Registered users ===");
        foreach (var u in UserRegistry)
        {
            Console.WriteLine($"Name: {u.Name}\n" +
                              $"Email: ({u.Email})\n" +
                              $"User type: {u.GetType().Name}\n" +
                              $"User ID: {u.UserId}\n" +
                              $"\n" +
                              $"-----------------------\n");
        }

        MenuActions.Pause();
    }
}