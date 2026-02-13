namespace Arbeidskrav1_Sem2.LibraryAndMedia;

public class EBook : Media
{
    /// <summary>
    /// File size for the Ebook.
    /// Accepts '.' and ',' decimal separators.
    /// </summary>
    public double FileSize { get; }
    
    /// <summary>
    /// Initializes title, author, year published and filesize for Ebook object.
    /// </summary>
    /// <param name="title"></param>
    /// <param name="author"></param>
    /// <param name="yearpublished"></param>
    /// <param name="filesize"></param>
    public EBook(string title, string author, int yearpublished, double filesize) 
        : base(title, author, yearpublished)
    {
        FileSize = filesize;
        LoanPeriodDays = 21;
    }

    /// <summary>
    /// Shows information about the media.
    /// </summary>
    /// <returns></returns>
    public override string ShowInfo()
    {
        return $"Title: {Title}\n" +
               $"Author: {Author}\n" +
               $"Published Year: {YearPublished}\n" +
               $"File Size: {FileSize} MB\n" +
               $"Load period days: {LoanPeriodDays} days";
    }
}