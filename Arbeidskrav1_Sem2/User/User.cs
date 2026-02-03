using Arbeidskrav1_Sem2.Library;

namespace Arbeidskrav1_Sem2.User;

public abstract class User
{
    protected string UserID { get; private set; }
    protected string Name { get; private set; }
    protected string Email { get; private set; }
    
    protected List<Media> BorrowedMedia { get; private set; }
    
    /// <summary>
    /// name = ""
    /// email = ""
    /// </summary>
    /// <param name="name"></param>
    /// <param name="email"></param>
    protected User(string name, string email)
    {
        UserID = Guid.NewGuid().ToString();
        Name = name;
        Email = email;

        BorrowedMedia = new List<Media>();
    }

    public abstract bool CanBorrowMedia();
}