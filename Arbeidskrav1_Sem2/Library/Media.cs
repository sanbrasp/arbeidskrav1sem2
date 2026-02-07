using System.Text.Json.Serialization;

namespace Arbeidskrav1_Sem2.LibraryAndMedia;

[JsonDerivedType(typeof(Book), typeDiscriminator: "book")]
[JsonDerivedType(typeof(AudioBook), typeDiscriminator: "audiobook")]
[JsonDerivedType(typeof(EBook), typeDiscriminator: "ebook")]
[JsonDerivedType(typeof(Journal), typeDiscriminator: "journal")]

public abstract class Media
{
    // Properties
    public string MediaID { get; }
    public string Title { get; protected set; }
    public string Author { get; protected set; } // Added because media should have an author
    public int YearPublished { get; protected set; }
    public bool IsBorrowed { get; protected set; }
    public int LoanPeriodDays { get; protected set; }
    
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