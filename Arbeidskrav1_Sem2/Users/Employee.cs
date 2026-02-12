namespace Arbeidskrav1_Sem2.Users;

public class Employee : User
{
    /// <summary>
    /// Creates an Employee
    /// with the specified name and email.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="email"></param>
    public Employee(string name, string email)
        : base(name, email)
    {
        // No need for body here
    }

    /// <summary>
    /// Determines whether Employee is allowed to borrow more media.
    /// Employee can borrow up to 10 media at a time.
    /// </summary>
    /// <returns></returns>
    public override bool CanBorrowMedia()
    {
        return BorrowedMedia.Count is >= 0 and < 10;
    }
}