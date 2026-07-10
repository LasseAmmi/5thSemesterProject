using Dapper;
using Npgsql;
using Backend.Models;

namespace Backend.DAL;

public class JuiceDAO : BaseDAO, IJuiceDAO
{

    public JuiceDAO(string connectionString) : base(connectionString)
    {
        CreateConnection();
    }

    // Retrieves all juice records.
    public List<Juice> GetAllJuices()
    {
        try
        {
            var sql = "SELECT id, production_date, volume, juice_type, grape_id, harvest_id FROM juices";
            return _connection.Query<Juice>(sql).ToList();
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to retrieve all juices: " + ex.Message, ex);
        }
    }

    // Retrieves a juice by id.
    public Juice? GetJuiceById(int id)
    {
        try
        {
            var sql = "SELECT id, production_date, volume, juice_type, grape_id, harvest_id FROM juices WHERE id = @Id";
            return _connection.QueryFirstOrDefault<Juice>(sql, new { Id = id });
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to retrieve juice by id: " + ex.Message, ex);
        }
    }

    // Creates a new juice record.
    public int CreateJuice(Juice juice)
    {
        try
        {
            const string sql = "INSERT INTO juices (production_date, volume, juice_type, grape_id, harvest_id) VALUES (@ProductionDate, @Volume, @JuiceType, @GrapeId, @HarvestId) RETURNING id";
            return _connection.ExecuteScalar<int>(sql, juice);
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to create juice: " + ex.Message, ex);
        }
    }

    // Updates an existing juice.
    public bool UpdateJuice(Juice juice)
    {
        try
        {
            const string sql = "UPDATE juices SET production_date = @ProductionDate, volume = @Volume, juice_type = @JuiceType, grape_id = @GrapeId, harvest_id = @HarvestId WHERE id = @Id";
            return _connection.Execute(sql, juice) > 0;
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to update juice: " + ex.Message, ex);
        }
    }

    // Deletes a juice by id.
    public bool DeleteJuice(int id)
    {
        try
        {
            const string sql = "DELETE FROM juices WHERE id = @Id";
            return _connection.Execute(sql, new { Id = id }) > 0;
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to delete juice: " + ex.Message, ex);
        }
    }
}
