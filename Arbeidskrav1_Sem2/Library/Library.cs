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

    public void BorrowMedia(string mediaid, string userid)
    {
        // check if user can borrow
        // update status for book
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