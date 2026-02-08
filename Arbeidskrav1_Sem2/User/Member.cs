using Arbeidskrav1_Sem2.LibraryAndMedia;
using Arbeidskrav1_Sem2.Users;

namespace Arbeidskrav1_Sem2.Users;

public class Member : User
{
    public Member(string name, string email) 
        : base(name, email)
    {
        // No need for body here
    }

    public override bool CanBorrowMedia()
    {
        return BorrowedMedia.Count >= 0 && BorrowedMedia.Count < 5;
    }
}