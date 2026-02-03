using Arbeidskrav1_Sem2.User;
using Arbeidskrav1_Sem2.Library;

namespace Arbeidskrav1_Sem2;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, Library!");
        Console.WriteLine();

        Member member = new Member("Kari Nordmann", "kari@nordmann.com");
        Member member2 = new Member("Eggbert Bertsson", "egg@bert.com");
        Book book1 = new Book("The best book ever", "Winnie The Pooh", 2026);
        Book book2 = new Book("One Book", "The Authore", 2009);

        Console.WriteLine(member.CanBorrowMedia());
        Console.WriteLine(member2.CanBorrowMedia());

        Console.WriteLine(book1.ShowInfo());
        Console.WriteLine(book2.ShowInfo());
    }
}