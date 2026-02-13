using System.Text.Json.Serialization;
using Arbeidskrav1_Sem2.Users;

namespace Arbeidskrav1_Sem2.LibraryAndMedia;

public class Loan
{
    /// <summary>
    /// ID of the user who borrowed the media.
    /// Stored in JSON for persistence.
    /// </summary>
    [JsonInclude]
    public string UserId { get; private set; }
    /// <summary>
    /// ID of the borrowed media item.
    /// </summary>
    [JsonInclude]
    public string MediaId { get; private set; }
    /// <summary>
    /// Unique ID for this loan.
    /// </summary>
    [JsonInclude]
    public string LoanId { get; private set; } // Auto generated
    /// <summary>
    /// Reference to the actual media object.
    /// Ignored by JSON and restored at runtime.
    /// </summary>
    [JsonIgnore]
    public Media Media { get; internal set; }
    /// <summary>
    /// Reference to the actual user object.
    /// Ignored by JSON and restored at runtime.
    /// </summary>
    [JsonIgnore]
    public User User { get; internal set; }
    /// <summary>
    /// Date for when the media was
    /// borrowed.
    /// </summary>
    [JsonInclude]
    public DateTime LoanDate { get; private set; }
    /// <summary>
    /// Date for when the media is expected
    /// to be returned.
    /// </summary>
    [JsonInclude]
    public DateTime ExpectedReturnDate { get; private set; }
    /// <summary>
    /// Date for when the media was returned.
    /// Null if the loan is still active.
    /// </summary>
    [JsonInclude]
    public DateTime? ReturnDate { get; private set; }

    /// <summary>
    /// Parameterless constructor used by JSON deserialization.
    /// </summary>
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
    /// False if media is already returned.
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