using Arbeidskrav1_Sem2.Library;

namespace Arbeidskrav1_Sem2.User;

public abstract class User
{
    public string UserID { get; }
    public string Name { get; private set; }
    public string Email { get; private set; }

    private readonly List<Media> _borrowedMedia = new();
    public IReadOnlyList<Media> BorrowedMedia => _borrowedMedia;
    
    protected User(string name, string email)
    {
        UserID = Guid.NewGuid().ToString();
        Name = name;
        Email = email;
    }
    
    /// <summary>
    /// Abstract method in abstract class 'User'
    /// </summary>
    /// <returns></returns>
    public abstract bool CanBorrowMedia();
}