using Arbeidskrav1_Sem2.User;
using Arbeidskrav1_Sem2.Library;
using Arbeidskrav1_Sem2.Interface;

namespace Arbeidskrav1_Sem2;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, Library!");
        Console.WriteLine();
        List<Media> library = new List<Media>();

        Member member = new Member("Kari Nordmann", "kari@nordmann.com");
        Member member2 = new Member("Eggbert Bertsson", "egg@bert.com");
        Book book1 = new Book("The best book ever", "Winnie The Pooh", 110, 2026);
        Book book2 = new Book("One Book", "The Authore", 240, 1998);
        AudioBook audiobook1 = new AudioBook("The Audiobook", "The actual Author", 2008, 78.25);
        EBook ebook1 = new EBook("The EBOOK!", "Some Random Writer", 2012, 17.6);
        Journal journal1 = new Journal("National Geographic", "Various authors", 2, "February", 2026);
        Employee employee1 = new Employee("Boss Bossington", "boss@bossington.com");

        Console.WriteLine();
        Console.WriteLine("Can users borrow media?");
        
        Console.WriteLine(member.CanBorrowMedia());
        Console.WriteLine(member2.CanBorrowMedia());
        Console.WriteLine(employee1.CanBorrowMedia());

        Console.WriteLine();
        Console.WriteLine("Show info about media:");
        
        Console.WriteLine(book1.ShowInfo());
        Console.WriteLine(book2.ShowInfo());
        Console.WriteLine(audiobook1.ShowInfo());
        Console.WriteLine(ebook1.ShowInfo());
        Console.WriteLine();
        Console.WriteLine(journal1.ShowInfo());

        Console.WriteLine();
        Console.WriteLine("Are ALL users allowed to add media?");
        Console.WriteLine(employee1.AddMedia(book1, library));
        // member.AddMedia(book2, library); / Is not allowed to use the method
    }
}