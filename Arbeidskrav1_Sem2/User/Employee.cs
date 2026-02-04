using Arbeidskrav1_Sem2.Interface;
using Arbeidskrav1_Sem2.LibraryAndMedia;

namespace Arbeidskrav1_Sem2.Users;

public class Employee : User, IMediaRegistrar
{
    public Employee(string name, string email) 
        : base(name, email)
    {
        // No need for body here
    }

    public override bool CanBorrowMedia()
    {
        return BorrowedMedia.Count switch
        {
            <= 0 => true,
            >= 10 => false,
            _ => BorrowedMedia.Count >= 0
        };
    }

    public string AddMedia(Media media, List<Media> library)
    {
        library.Add(media);
        return $"Employee '{Name}' added '{media.Title}' by '{media.Author}' to library";
    }
}