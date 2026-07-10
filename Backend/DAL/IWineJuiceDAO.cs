namespace Backend.DAL;

using Backend.Models;

public interface IWineJuiceDAO
{
    List<WineJuice> GetAllWineJuices();
    WineJuice? GetWineJuiceById(int id);
    int CreateWineJuice(WineJuice wineJuice);
    bool UpdateWineJuice(WineJuice wineJuice);
    bool DeleteWineJuice(int id);
}
