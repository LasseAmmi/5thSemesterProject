using Dapper;
using Npgsql;
using Backend.Models;

namespace Backend.DAL;

public class HarvestDAO : BaseDAO, IHarvestDAO
{

    public HarvestDAO(string connectionString) : base(connectionString)
    {
        CreateConnection();
    }

    // Retrieves all harvest records.
    public List<Harvest> GetAllHarvests()
    {
        try
        {
            var sql = "SELECT id, weight, harvest_date, grape_id FROM harvests";
            return _connection.Query<Harvest>(sql).ToList();
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to retrieve all harvests: " + ex.Message, ex);
        }
    }

    // Retrieves a harvest by its id.
    public Harvest? GetHarvestById(int id)
    {
        try
        {
            var sql = "SELECT id, weight, harvest_date, grape_id FROM harvests WHERE id = @Id";
            return _connection.QueryFirstOrDefault<Harvest>(sql, new { Id = id });
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to retrieve harvest by id: " + ex.Message, ex);
        }
    }

    // Creates a new harvest record.
    public int CreateHarvest(Harvest harvest)
    {
        try
        {
            const string sql = "INSERT INTO harvests (weight, harvest_date, grape_id) VALUES (@Weight, @HarvestDate, @GrapeId) RETURNING id";
            return _connection.ExecuteScalar<int>(sql, harvest);
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to create harvest: " + ex.Message, ex);
        }
    }

    // Updates an existing harvest record.
    public bool UpdateHarvest(Harvest harvest)
    {
        try
        {
            const string sql = "UPDATE harvests SET weight = @Weight, harvest_date = @HarvestDate, grape_id = @GrapeId WHERE id = @Id";
            return _connection.Execute(sql, harvest) > 0;
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to update harvest: " + ex.Message, ex);
        }
    }

    // Deletes a harvest by its id.
    public bool DeleteHarvest(int id)
    {
        try
        {
            const string sql = "DELETE FROM harvests WHERE id = @Id";
            return _connection.Execute(sql, new { Id = id }) > 0;
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to delete harvest: " + ex.Message, ex);
        }
    }
}
