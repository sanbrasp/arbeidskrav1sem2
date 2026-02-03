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

        Member member1 = new Member("Kari Nordmann", "kari@nordmann.com");
        Employee employee1 = new Employee("Boss Bossington", "boss@bossington.com");
        Book book1 = new Book("The best book ever", "Winnie The Pooh", 110, 2026);
        AudioBook audiobook1 = new AudioBook("The Audiobook", "The actual Author", 2008, 78.25);
        EBook ebook1 = new EBook("The EBOOK!", "Some Random Writer", 2012, 17.6);
        Journal journal1 = new Journal("National Geographic", "Various authors", 2, "February", 2026);
        
        Console.WriteLine();
        
        Console.WriteLine("Are ALL users allowed to add media?");
        Console.WriteLine(employee1.AddMedia(book1, library));
        // member1.AddMedia(book2, library); / Is not allowed to use the method
        
        Console.WriteLine();
        
        Console.WriteLine("Testing new classes Library and LoanRecords:");
        LoanRecord loanrecord1 =  new LoanRecord();
        
        
    }
}