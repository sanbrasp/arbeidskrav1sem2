namespace Arbeidskrav1_Sem2.LibraryAndMedia;

public class Book : Media
{
    /// <summary>
    /// Number of pages for a Book object.
    /// </summary>
    public int NumberOfPages { get; }
    
    /// <summary>
    /// Initializes title, author, number of pages and year published for Book object.
    /// </summary>
    /// <param name="title"></param>
    /// <param name="author"></param>
    /// <param name="numberofpages"></param>
    /// <param name="yearpublished"></param>
    public Book(string title, string author, int numberofpages, int yearpublished) 
        : base(title, author, yearpublished)
    {
        NumberOfPages = numberofpages;
        LoanPeriodDays = 14;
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
              $"Number of Pages: {NumberOfPages}\n" +
              $"Loan Period Days: {LoanPeriodDays} days";
    }
}