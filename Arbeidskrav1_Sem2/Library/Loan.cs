using Arbeidskrav1_Sem2.Users;

namespace Arbeidskrav1_Sem2.LibraryAndMedia;

public class Loan
{
    public string LoanId { get; } // Auto generated
    
    public Media Media { get; private set; }
    public User User { get; private set; }
    
    public DateTime LoanDate { get; }
    public DateTime ExpectedReturnDate { get; }
    public DateTime? ReturnDate { get; }
    
    public Loan(User user, Media media)
    { 
        LoanId = Guid.NewGuid().ToString();
        this.User = user;
        this.Media = media;
        LoanDate = DateTime.Now;
        ExpectedReturnDate = LoanDate.AddDays(media.LoanPeriodDays);
    }

    /// <summary>
    /// Checks overdue status
    /// True or False
    /// </summary>
    /// <returns></returns>
    public bool IsOverdue()
    {
        if (ReturnDate != null)
            return false;
        
        bool overdue = DateTime.Now > ExpectedReturnDate;
        
        return overdue;
    }
}