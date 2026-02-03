namespace Arbeidskrav1_Sem2.Library;

public class EBook : Media
{
    public double FileSize { get; protected set; }
    
    public EBook(string title, string author, int yearpublished, double filesize) : base(title, author, yearpublished)
    {
        Author = author;
        Title = title;
        FileSize = filesize;
        LoanPeriodDays = 21;
    }

    public override string ShowInfo()
    {
        return $"Title: {Title}\n" +
               $"Author: {Author}\n" +
               $"Published Year: {YearPublished}\n" +
               $"File Size: {FileSize} MB\n" +
               $"Load period days: {LoanPeriodDays} days";
    }
}