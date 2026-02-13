namespace Arbeidskrav1_Sem2.LibraryAndMedia;

public class Journal : Media
{
    /// <summary>
    /// Issue number for the Journal.
    /// </summary>
    public int IssueNumber { get; }
    /// <summary>
    /// Month of release for the Journal.
    /// </summary>
    public int Month { get; }
    
    /// <summary>
    /// Initializes title, author, issue number, month and year published for Journal object.
    /// Inherits from baseclass.
    /// </summary>
    /// <param name="title"></param>
    /// <param name="author"></param>
    /// <param name="issuenumber"></param>
    /// <param name="month"></param>
    /// <param name="yearpublished"></param>
    public Journal(string title, string author, int issuenumber, int month, int yearpublished) 
        : base(title, author, yearpublished)
    {
        IssueNumber = issuenumber;
        Month = month;
        LoanPeriodDays = 3;
    }

    /// <summary>
    /// Shows info about the media.
    /// </summary>
    /// <returns></returns>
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