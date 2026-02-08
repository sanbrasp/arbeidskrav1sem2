namespace Arbeidskrav1_Sem2.LibraryAndMedia;

public class Journal : Media
{
    public int IssueNumber { get; }
    public string Month { get; }
    
    public Journal(string title, string author, int issuenumber, string month, int yearpublished) 
        : base(title, author, yearpublished)
    {
        IssueNumber = issuenumber;
        Month = month;
        LoanPeriodDays = 3;
    }

    public override string ShowInfo()
    {
        return $"Title: {Title}\n" +
               $"Author: {Author}\n" +
               $"Issue number: {IssueNumber}\n" +
               $"Month: {Month}\n" +
               $"Published Year: {YearPublished}\n" +
               $"Load period days: {LoanPeriodDays} days";
    }
}