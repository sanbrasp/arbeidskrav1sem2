using System.Text.Json.Serialization;
using Arbeidskrav1_Sem2.LibraryAndMedia;

namespace Arbeidskrav1_Sem2.Users;

[JsonDerivedType(typeof(Member), typeDiscriminator: "member")]
[JsonDerivedType(typeof(Employee), typeDiscriminator: "employee")]

public abstract class User
{
    /// <summary>
    /// Unique user ID
    /// </summary>
    [JsonInclude]
    public string UserId { get; private set; }
    /// <summary>
    /// Full name of user
    /// </summary>
    [JsonInclude]
    public string Name { get; private set; }
    /// <summary>
    /// Email of user.
    /// Must contain '@'.
    /// </summary>
    [JsonInclude]
    public string Email { get; private set; }
    /// <summary>
    ///  IDs of media currently borrowed by the user.
    /// Stored for JSON persistence.
    /// </summary>
    [JsonInclude] // Stored in JSON: Only IDs of borrowed media:
    public List<string> BorrowedMediaIds { get; private set; } = new();
    
    [JsonIgnore] // Runtime-only actual Media references
    private readonly List<Media> _borrowedMedia = new();
    /// <summary>
    /// Runtime list of borrowed media objects.
    /// </summary>
    [JsonIgnore]
    public IReadOnlyList<Media> BorrowedMedia => _borrowedMedia;
    
    protected User(string name, string email)
    {
        UserId = Guid.NewGuid().ToString();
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
        if (!_borrowedMedia.Contains(media))
            _borrowedMedia.Add(media);
        if (!BorrowedMediaIds.Contains(media.MediaId))
            BorrowedMediaIds.Add(media.MediaId);
    }

    /// <summary>
    /// Allows User to
    /// remove media from their list
    /// </summary>
    /// <param name="media"></param>
    public void Return(Media media)
    {
        _borrowedMedia.Remove(media);
        BorrowedMediaIds.Remove(media.MediaId);
    }

    /// <summary>
    /// Rebuilds runtime media references after JSON deserialization
    /// by matching stored media IDs to actual Media objects.
    /// </summary>
    /// <param name="allMedia"></param>
    public void RestoreBorrowedMediaReferences(IEnumerable<Media> allMedia)
    {
        _borrowedMedia.Clear();

        foreach (var id in BorrowedMediaIds)
        {
            var media = allMedia.FirstOrDefault(m => m.MediaId == id);
            if (media != null)
                _borrowedMedia.Add(media);
        }
    }
}