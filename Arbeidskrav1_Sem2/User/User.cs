using System.Text.Json.Serialization;
using Arbeidskrav1_Sem2.LibraryAndMedia;
using Arbeidskrav1_Sem2.Users;

namespace Arbeidskrav1_Sem2.Users;

[JsonDerivedType(typeof(Member), typeDiscriminator: "member")]
[JsonDerivedType(typeof(Employee), typeDiscriminator: "employee")]

public abstract class User
{
    [JsonInclude]
    public string UserID { get; private set; }
    [JsonInclude]
    public string Name { get; private set; }
    [JsonInclude]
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
    /// Checks if user is allowed to
    /// borrow media.
    /// </summary>
    /// <returns></returns>
    public abstract bool CanBorrowMedia();

    /// <summary>
    /// Allows User to add
    /// borrowed media to their list
    /// </summary>
    public void Borrow(Media media)
    {
        _borrowedMedia.Add(media);
    }

    /// <summary>
    /// Allows User to
    /// remove media from their list
    /// </summary>
    /// <param name="media"></param>
    public void Return(Media media)
    {
        _borrowedMedia.Remove(media);
    }
}