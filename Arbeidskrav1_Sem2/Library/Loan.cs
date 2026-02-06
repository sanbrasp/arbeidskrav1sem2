using Arbeidskrav1_Sem2.Users;

namespace Arbeidskrav1_Sem2.LibraryAndMedia;

public class Loan
{
    public string LoanId { get; } // Auto generated
    
    public Media Media { get; private set; }
    public User User { get; private set; }
    
    public DateTime LoanDate { get; private set; }
    public DateTime ExpectedReturnDate { get; private set; }
    public DateTime? ReturnDate { get; private set; }
    
    public Loan(User user, Media media)
    { 
        LoanId = Guid.NewGuid().ToString();
        this.User = user;
        this.Media = media;
        LoanDate = DateTime.Now;
        ExpectedReturnDate = LoanDate.AddDays(media.LoanPeriodDays);
    }

    /// <summary>
    /// Show overdue status
    /// True or False
    /// </summary>
    /// <returns></returns>
    public bool IsOverdue()
    {
        if (ReturnDate != null)
            return false;
        
        bool overdue = DateTime.Now > ExpectedReturnDate;

        Console.WriteLine($"=== Overdue Status ===");
        Console.WriteLine(overdue ? "The media is overdue." : "The media is not overdue.");
        return overdue;
    }
}