using Dapper;
using Npgsql;
using Backend.Models;

namespace Backend.DAL;

public class WineDAO : BaseDAO, IWineDAO
{

    public WineDAO(string connectionString) : base(connectionString)
    {
        CreateConnection();
    }

    // Retrieves all wine records including their juice composition.
    public List<Wine> GetAllWines()
    {
        List<Wine> wines = new List<Wine>();
        try
        {
        var sql = "SELECT id, name, vintage_year, volume FROM wines";
        wines = _connection.Query<Wine>(sql).ToList();
        foreach (var wine in wines)
        {
            wine.WineJuices = GetWineJuicesForWine(wine.Id);
        }
        return wines;
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to retrieve all wines: " + ex.Message, ex);
        }
    }

    // Retrieves a wine by its id including composition details.
    public Wine? GetWineById(int id)
    {
        Wine? wine = null;
        try
        {
        var sql = "SELECT id, name, vintage_year, volume FROM wines WHERE id = @Id";
        wine = _connection.QueryFirstOrDefault<Wine>(sql, new { Id = id });
        if (wine != null)
        {
            wine.WineJuices = GetWineJuicesForWine(wine.Id);
        }
        return wine;
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to retrieve wine by id: " + ex.Message, ex);
        }
    }

    // Creates a new wine record and saves its composition.
    public int CreateWine(Wine wine)
    {
        int wineId = -1;
        try
        {
            const string sql = "INSERT INTO wines (name, vintage_year, volume) VALUES (@Name, @VintageYear, @Volume) RETURNING id";
            wineId = _connection.ExecuteScalar<int>(sql, wine);
            SaveWineJuices(wineId, wine.WineJuices, wine.Volume);
            return wineId;
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to create wine: " + ex.Message, ex);
        }
    }

    // Updates an existing wine and its composition.
    public bool UpdateWine(Wine wine)
    {
        bool updated = false;
        try
        {
            const string sql = "UPDATE wines SET name = @Name, vintage_year = @VintageYear, volume = @Volume WHERE id = @Id";
            updated = _connection.Execute(sql, wine) > 0;
            if (updated)
            {
                SaveWineJuices(wine.Id, wine.WineJuices, wine.Volume);
            }
            return updated;
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to update wine: " + ex.Message, ex);
        }
    }

    // Deletes a wine by id.
    public bool DeleteWine(int id)
    {
        try
        {
            const string sql = "DELETE FROM wines WHERE id = @Id";
            return _connection.Execute(sql, new { Id = id }) > 0;
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to delete wine: " + ex.Message, ex);
        }
    }

    //Helper method to retrieve the juice composition for a specific wine.
    private Dictionary<int, int> GetWineJuicesForWine(int wineId)
    {
        try
        {
            const string sql = "SELECT juice_id, percentage FROM wine_compositions WHERE wine_id = @WineId";
            return _connection.Query<(int JuiceId, int Percentage)>(sql, new { WineId = wineId })
                .ToDictionary(x => x.JuiceId, x => x.Percentage);
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to retrieve wine juices: " + ex.Message, ex);
        }
    }

    // Saves wine composition entries for a wine.
    private void SaveWineJuices(int wineId, Dictionary<int, int> wineJuices, double volume)
    {
        try
        {
            const string deleteSql = "DELETE FROM wine_compositions WHERE wine_id = @WineId";
            _connection.Execute(deleteSql, new { WineId = wineId });
            const string insertSql = "INSERT INTO wine_compositions (wine_id, juice_id, percentage) VALUES (@WineId, @JuiceId, @Percentage)";
            foreach (var entry in wineJuices)
            {
                _connection.Execute(insertSql, new { WineId = wineId, JuiceId = entry.Key, Percentage = entry.Value });
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to save wine juices: " + ex.Message, ex);
        }
    }
}
