using Arbeidskrav1_Sem2.LibraryAndMedia;

namespace Arbeidskrav1_Sem2.Users;

public class Employee : User
{
    public Employee(string name, string email)
        : base(name, email)
    {
        // No need for body here
    }

    public override bool CanBorrowMedia()
    {
        return BorrowedMedia.Count is >= 0 and < 10;
    }
}