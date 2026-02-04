using Arbeidskrav1_Sem2.Users;
using Arbeidskrav1_Sem2.LibraryAndMedia;

namespace Arbeidskrav1_Sem2;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Testing classes and methods:");
        Library library = new Library();
        Employee employee1 = new Employee("Petrus Petrunellus", "Petrus@Pewpew.com");
        Member member1 = new Member("Member Memberson", "member@member.com");
        Book book1 = new Book("Hubububu", "Tarzan", 222, 2007);

        Console.WriteLine(library.AddMedia(book1, employee1));
        Console.WriteLine(library.AddMedia(book1, member1));
    }
}