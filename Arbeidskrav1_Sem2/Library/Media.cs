namespace Arbeidskrav1_Sem2.Library;

public abstract class Media
{
    // Properties
    public string MediaID;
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
    
    // Abstract method - must be implemented by all child classes
    public abstract string ShowInfo();
}