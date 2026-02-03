using Arbeidskrav1_Sem2.Library;

namespace Arbeidskrav1_Sem2.Interface;

public interface IMediaRegistrar
{
    string AddMedia(Media media, List<Media> library);
}