using Arbeidskrav1_Sem2.Library;

namespace Arbeidskrav1_Sem2.Interface;

public interface IMediaRegistrar
{
    void AddMedia(Media media, List<Media> library);
}