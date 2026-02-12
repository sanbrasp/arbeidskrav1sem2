using System.Text.Json.Serialization;
using Arbeidskrav1_Sem2.Users;

namespace Arbeidskrav1_Sem2.LibraryAndMedia;

public class Loan
{
    [JsonInclude]
    public string UserId { get; private set; }
    [JsonInclude]
    public string MediaId { get; private set; }
    [JsonInclude]
    public string LoanId { get; private set; } // Auto generated
    [JsonIgnore]
    public Media Media { get; internal set; }
    [JsonIgnore]
    public User User { get; internal set; }
    [JsonInclude]
    public DateTime LoanDate { get; private set; }
    [JsonInclude]
    public DateTime ExpectedReturnDate { get; private set; }
    [JsonInclude]
    public DateTime? ReturnDate { get; private set; }

    public Loan()
    {
        // Does not have a body, used by JSON Serializer
    }
    
    internal Loan(User user, Media media)
    { 
        LoanId = Guid.NewGuid().ToString();
        this.User = user;
        this.Media = media;
        UserId = user.UserId;
        MediaId = media.MediaId;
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
    
    /// <summary>
    /// Allows setting of the
    /// property ReturnDate
    /// </summary>
    public void SetReturnDate()
    {
        ReturnDate = DateTime.Now;
    }
}