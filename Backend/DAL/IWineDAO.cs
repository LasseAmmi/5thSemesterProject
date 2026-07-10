namespace Backend.DAL;

using Backend.Models;

public interface IWineDAO
{
    List<Wine> GetAllWines();
    Wine? GetWineById(int id);
    int CreateWine(Wine wine);
    bool UpdateWine(Wine wine);
    bool DeleteWine(int id);
}
