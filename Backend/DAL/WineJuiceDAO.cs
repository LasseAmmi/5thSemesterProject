using Dapper;
using Npgsql;
using Backend.Models;

namespace Backend.DAL;

public class WineJuiceDAO : BaseDAO, IWineJuiceDAO
{
    public WineJuiceDAO(string connectionString) : base(connectionString)
    {
        CreateConnection();
    }

    // Retrieves all wine-juice records.
    public List<WineJuice> GetAllWineJuices()
    {
        try
        {
            var sql = "SELECT id, volume, percentage, juice_id FROM wine_juices";
            return _connection.Query<WineJuice>(sql).ToList();
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to retrieve all wine juices: " + ex.Message, ex);
        }
    }

    // Retrieves a wine juice entry by id.
    public WineJuice? GetWineJuiceById(int id)
    {
        try
        {
            var sql = "SELECT id, volume, percentage, juice_id FROM wine_juices WHERE id = @Id";
            return _connection.QueryFirstOrDefault<WineJuice>(sql, new { Id = id });
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to retrieve wine juice by id: " + ex.Message, ex);
        }
    }


    // Creates a new wine juice record.
    public int CreateWineJuice(WineJuice wineJuice)
    {
        try
        {
            const string sql = "INSERT INTO wine_juices (volume, percentage, juice_id) VALUES (@Volume, @Percentage, @JuiceId) RETURNING id";
            return _connection.ExecuteScalar<int>(sql, wineJuice);
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to create wine juice: " + ex.Message, ex);
        }
    }

    // Updates an existing wine juice record.
    public bool UpdateWineJuice(WineJuice wineJuice)
    {
        try
        {
            const string sql = "UPDATE wine_juices SET volume = @Volume, percentage = @Percentage, juice_id = @JuiceId WHERE id = @Id";
            return _connection.Execute(sql, wineJuice) > 0;
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to update wine juice: " + ex.Message, ex);
        }
    }

    // Deletes a wine juice record by id.
    public bool DeleteWineJuice(int id)
    {
        try
        {
            const string sql = "DELETE FROM wine_juices WHERE id = @Id";
            return _connection.Execute(sql, new { Id = id }) > 0;
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to delete wine juice: " + ex.Message, ex);
        }
    }
}
