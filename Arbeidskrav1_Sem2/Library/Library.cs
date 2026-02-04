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
    
    public void AddMedia(Media media, User user)
    {
        // Code logic
    }

    public void RegisterNewUser(User user)
    {
        // Code logic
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