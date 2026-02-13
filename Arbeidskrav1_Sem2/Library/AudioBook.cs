namespace Arbeidskrav1_Sem2.LibraryAndMedia;

public class AudioBook : Media
{
    /// <summary>
    /// Duration for AudioBook object.
    /// Accepts '.' and ',' decimal separators.
    /// </summary>
    public double Duration { get; }
    
    /// <summary>
    /// Initializes title, author, year published and duration for AudioBook object.
    /// </summary>
    /// <param name="title"></param>
    /// <param name="author"></param>
    /// <param name="yearpublished"></param>
    /// <param name="duration"></param>
    public AudioBook(string title, string author, int yearpublished, double duration) 
        : base(title, author, yearpublished)
    {
        Duration = duration;
        LoanPeriodDays = 7;
    }

    /// <summary>
    /// Shows info about the media.
    /// </summary>
    /// <returns></returns>
    public override string ShowInfo()
    {
        return $"Title: {Title}\n" +
               $"Author: {Author}\n" +
               $"Published Year: {YearPublished}\n" +
               $"Duration: {Duration} minutes\n" +
               $"Load period days: {LoanPeriodDays} days";
    }
}