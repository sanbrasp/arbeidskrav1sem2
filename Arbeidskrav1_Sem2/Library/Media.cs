using System.Text.Json.Serialization;

namespace Arbeidskrav1_Sem2.LibraryAndMedia;

[JsonDerivedType(typeof(Book), typeDiscriminator: "book")]
[JsonDerivedType(typeof(AudioBook), typeDiscriminator: "audiobook")]
[JsonDerivedType(typeof(EBook), typeDiscriminator: "ebook")]
[JsonDerivedType(typeof(Journal), typeDiscriminator: "journal")]

public abstract class Media
{
    // Properties
    [JsonInclude]
    public string MediaID { get; private set; }
    [JsonInclude]
    public string Title { get; private set; }
    [JsonInclude]
    public string Author { get; private set; } // Added because media should have an author
    [JsonInclude]
    public int YearPublished { get; private set; }
    [JsonInclude]
    public bool IsBorrowed { get; private set; }
    [JsonInclude]
    public int LoanPeriodDays { get; protected init; }
    
    // Constructor
    protected Media(string title, string author, int yearpublished)
    {
        Title = title;
        Author = author;
        YearPublished = yearpublished;
        MediaID = Guid.NewGuid().ToString();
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