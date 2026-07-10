namespace Backend.DAL;

using Backend.Models;

public interface IGrapeDAO
{
    List<Grape> GetAllGrapes();
    Grape? GetGrapeById(int id);
    bool UpdateGrape(Grape grape);
    bool DeleteGrape(int id);
    int CreateGrape(Grape grape);
}
