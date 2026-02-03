namespace Arbeidskrav1_Sem2.User;

public class Member : User
{
    public Member(string name, string email) : base(name, email)
    {
        name = string.Empty;
        email = string.Empty;
    }

    public override bool CanBorrowMedia()
    {
        // Switch statement for cleaner code
        return BorrowedMedia.Count switch
        {
            <= 0 => true,
            >= 5 => false,
            _ => BorrowedMedia.Count >= 0
        };
    }
}