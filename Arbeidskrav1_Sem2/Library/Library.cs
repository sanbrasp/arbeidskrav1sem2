using Arbeidskrav1_Sem2.Users;
using Arbeidskrav1_Sem2.LibraryAndMedia;

namespace Arbeidskrav1_Sem2.LibraryAndMedia;


public class Library
{
    private readonly List<Media> _mediaRegistry = new();
    private readonly List<User> _userRegistry = new();
    private readonly List<LoanRecord> _loanRegistry = new();

    public IReadOnlyList<Media> MediaRegistry => _mediaRegistry;
    public IReadOnlyList<User> UserRegistry => _userRegistry;
    public IReadOnlyList<LoanRecord> LoanRegistry => _loanRegistry;
    
    /// <summary>
    /// Method that allows Employee to add new
    /// media to the library.
    /// </summary>
    /// <param name="media">Type of media</param>
    /// <param name="user">Who?</param>
    public string AddMedia(Media media, User user)
    {
        if (user is not Employee)
            throw new Exception("Only employees can add new media to system.");
        _mediaRegistry.Add(media);
        return $"Employee '{user.Name}' added '{media.Title}' by '{media.Author}' to library";
    }

    /// <summary>
    /// A method to add a new user to the system.
    /// Not allowed by Member class, only Employee.
    /// </summary>
    /// <param name="actor">Who wants to do the action?</param>
    /// <param name="name">Name of new user</param>
    /// <param name="email">New user's email</param>
    /// <exception cref="Exception"></exception>
    private void AddNewUser(User actor, string name, string email)
    {
        if (actor is not Employee)
            throw new Exception("This user is not an employee and cannot add new users.");
        Console.WriteLine($"{actor.Name} Added new user: '{name}' to the system.");
    }

    /// <summary>
    /// A method that allows a user to
    /// borrow media and set media status
    /// IsBorrowed to true. 
    /// </summary>
    /// <param name="mediaid"></param>
    /// <param name="userid"></param>
    public void BorrowMedia(string mediaId, string userId)
    {
        // check if user can borrow
        // update status for book
        // Find user:
        User user = _userRegistry.FirstOrDefault(u => u.UserID == userId);
        if (user == null)
        {
            Console.WriteLine("User not found.");
            return;
        }
        // Find media:
        Media media = _mediaRegistry.FirstOrDefault(m => m.MediaID == mediaId);
        if (media == null)
        {
            Console.WriteLine("Media not found.");
            return;
        }
        // Check if borrowed:
        if (media.IsBorrowed)
        {
            Console.WriteLine("Media is already borrowed.");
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
        // Borrow media:
        media.MarkAsBorrowed();
        user.Borrow(media);
        Console.WriteLine($"{user.Name} borrowed '{media.Title}'");
    }

    public void ReturnMedia(string mediaid, string userid)
    {
        // mark media as returned
        // update status for member's loan list
    }

    public void ShowAvailableMedia()
    {
        // Show all available (not loaned out) media in library
    }

    public void ShowMyLoans(string userid)
    {
        // Show user's active loans with return date
    }

    
    
    // error handling => borrowing unavailable media, member attempts to add new media
}