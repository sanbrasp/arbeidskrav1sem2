using System.Text.Json.Serialization;

namespace Arbeidskrav1_Sem2.LibraryAndMedia;

[JsonDerivedType(typeof(Book), typeDiscriminator: "book")]
[JsonDerivedType(typeof(AudioBook), typeDiscriminator: "audiobook")]
[JsonDerivedType(typeof(EBook), typeDiscriminator: "ebook")]
[JsonDerivedType(typeof(Journal), typeDiscriminator: "journal")]

public abstract class Media
{
    /// <summary>
    /// Unique identifier for media item.
    /// </summary>
    [JsonInclude]
    public string MediaId { get; private set; }
    /// <summary>
    /// Title of the media.
    /// </summary>
    [JsonInclude]
    public string Title { get; private set; }
    /// <summary>
    /// Author or creator of the media.
    /// </summary>
    [JsonInclude]
    public string Author { get; private set; } // Added because media should have an author
    /// <summary>
    /// The year the media was published (i.e., 1999).
    /// </summary>
    [JsonInclude]
    public int YearPublished { get; private set; }
    /// <summary>
    /// Indicates whether media is curently borrowed.
    /// </summary>
    [JsonInclude]
    public bool IsBorrowed { get; private set; }
    /// <summary>
    /// Number of days the media is available to be
    /// borrowed. Set by subclasses.
    /// </summary>
    [JsonInclude]
    public int LoanPeriodDays { get; protected init; }
    
    // Constructor
    protected Media(string title, string author, int yearpublished)
    {
        Title = title;
        Author = author;
        YearPublished = yearpublished;
        MediaId = Guid.NewGuid().ToString();
        IsBorrowed = false;
        LoanPeriodDays = 0;
    }
    
    /// <summary>
    /// Abstract method that shows info about
    /// targeted media.
    /// </summary>
    /// <returns></returns>
    public abstract string ShowInfo();
    
    /// <summary>
    /// Allows changing the status of
    /// media to borrowed / unavailable.
    /// </summary>
    public void MarkAsBorrowed()
    {
        IsBorrowed = true;
    }
    
    /// <summary>
    /// Allows changing the status of
    /// media to returned / available.
    /// </summary>
    public void MarkAsReturned()
    {
        IsBorrowed = false;
    }
}