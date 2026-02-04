using Arbeidskrav1_Sem2.Users;
using Arbeidskrav1_Sem2.LibraryAndMedia;

namespace Arbeidskrav1_Sem2.LibraryAndMedia;

public class LoanRecord
{
    private string _loanRecordID;
    
    public string User { get; protected set; }
    public DateTime LoanDate { get; }
    public DateTime ReturnBy { get; }
    public DateTime ReturnedDate { get; }
    public Media Media { get; protected set; }
    protected string _user { get; private set; }


    public LoanRecord(User user)
    {
        _loanRecordID = Guid.NewGuid().ToString();
        Media = Media;
        User = User;
        LoanDate = DateTime.Now;
        ReturnBy = DateTime.MaxValue;
        ReturnedDate = DateTime.Now;
    }

    public bool IsLate()
    {
        if (DateTime.Now > ReturnBy)
        {
            Console.WriteLine($"The media is late!");
            return true;
        }

        Console.WriteLine("The media was returned on time.");
        return false;
    }
}