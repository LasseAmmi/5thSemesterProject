namespace Backend.DAL;

using Backend.Models;

public interface IJuiceDAO
{
    List<Juice> GetAllJuices();
    Juice? GetJuiceById(int id);
    int CreateJuice(Juice juice);
    bool UpdateJuice(Juice juice);
    bool DeleteJuice(int id);
}
