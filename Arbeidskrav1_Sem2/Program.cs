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
        Book book1 = new Book("The best book ever", "Winnie The Pooh", 110, 2026);
        Book book2 = new Book("One Book", "The Authore", 240, 1998);
        AudioBook audiobook1 = new AudioBook("The Audiobook", "The actual Author", 2008, 78.25);
        EBook ebook1 = new EBook("The EBOOK!", "Some Random Writer", 2012, 17.6);
        Journal journal1 = new Journal("National Geographic", "Various authors", 2, "February", 2026);
        
        Console.WriteLine(member.CanBorrowMedia());
        Console.WriteLine(member2.CanBorrowMedia());

        Console.WriteLine(book1.ShowInfo());
        Console.WriteLine(book2.ShowInfo());
        Console.WriteLine(audiobook1.ShowInfo());
        Console.WriteLine(ebook1.ShowInfo());
        Console.WriteLine();
        Console.WriteLine(journal1.ShowInfo());
    }
}