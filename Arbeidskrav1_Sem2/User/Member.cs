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
        if (BorrowedMedia.Count <= 0)
            return true;
        if (BorrowedMedia.Count >= 5)
            return false;
        return BorrowedMedia.Count >= 0;
    }
}