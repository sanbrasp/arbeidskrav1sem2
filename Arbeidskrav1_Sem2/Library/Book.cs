namespace Arbeidskrav1_Sem2.LibraryAndMedia;

public class Book : Media
{
    public int NumberOfPages { get; private set; }
    
    public Book(string title, string author, int numberofpages, int yearpublished) 
        : base(title, author, yearpublished)
    {
        NumberOfPages = numberofpages;
        LoanPeriodDays = 14;
    }

    public override string ShowInfo()
    {
        return $"Title: {Title}\n" +
                          $"Author: {Author}\n" +
                          $"Published Year: {YearPublished}\n" +
                          $"Number of Pages: {NumberOfPages}\n" +
                          $"Loan Period Days: {LoanPeriodDays} days";
    }
}