namespace Arbeidskrav1_Sem2.Library;

public class AudioBook : Media
{
    public double Duration { get; protected set; }
    
    public AudioBook(string title, string author, int yearpublished, double duration) : base(title, author, yearpublished)
    {
        Author = author;
        Duration = duration;
        LoanPeriodDays = 7;
    }

    public override string ShowInfo()
    {
        return $"Title: {Title}\n" +
               $"Author: {Author}\n" +
               $"Published Year: {YearPublished}\n" +
               $"Duration: {Duration} minutes\n" +
               $"Load period days: {LoanPeriodDays} days";
    }
}