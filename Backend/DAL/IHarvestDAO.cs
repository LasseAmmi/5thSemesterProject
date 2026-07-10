namespace Backend.DAL;

using Backend.Models;

public interface IHarvestDAO
{
    List<Harvest> GetAllHarvests();
    Harvest? GetHarvestById(int id);
    int CreateHarvest(Harvest harvest);
    bool UpdateHarvest(Harvest harvest);
    bool DeleteHarvest(int id);
}
