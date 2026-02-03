namespace Arbeidskrav1_Sem2.Library;

public class Book : Media
{
    protected int NumberOfPages { get; private set; }
    
    
    public Book(string title, string author, int numberofpages, int yearpublished) 
        : base(title, author, yearpublished)
    {
        Author = author;
        Title = title;
        NumberOfPages = numberofpages;
        LoanPeriodDays = 14;
        IsBorrowed = false;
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