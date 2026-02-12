namespace Arbeidskrav1_Sem2.Users;

public class Member : User
{
    /// <summary>
    /// Creates a new Member with
    /// the specified name and email.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="email"></param>
    public Member(string name, string email) 
        : base(name, email)
    {
        // No need for body here
    }

    /// <summary>
    /// Determines if member is allowed to borrow
    /// more media. Members may borrow up to 5 media at a time.
    /// </summary>
    /// <returns></returns>
    public override bool CanBorrowMedia()
    {
        return BorrowedMedia.Count is >= 0 and < 5;
    }
}