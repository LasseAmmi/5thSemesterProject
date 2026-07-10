using Dapper;
using Npgsql;
using Backend.Models;

namespace Backend.DAL;

public class GrapeDAO : BaseDAO, IGrapeDAO
{

    public GrapeDAO(string connectionString) : base(connectionString)
    {
        CreateConnection();
    }

    // Retrieves a grape by its id.
    public Grape? GetGrapeById(int id)
    {
        Grape? grape = null;
        try
        {
            const string sql = "SELECT id, name, amountofstocks, description  FROM grapes WHERE id = @Id";
            grape = _connection.QueryFirstOrDefault<Grape>(sql, new { Id = id });
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to retrieve grape by id: " + ex.Message, ex);
        }
        return grape;
    }

    // Retrieves all grapes.
    public List<Grape> GetAllGrapes()
    {
        var grapes = new List<Grape>();
        try
        {
            const string sql = "SELECT id, name, description, amountofstocks FROM grapes";
            var result = _connection.Query<Grape>(sql);
            if (result != null && result.Any())
            {
                grapes = result.ToList();
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to retrieve all grapes: " + ex.Message, ex);
        }
        return grapes;
    }
    // Creates a new grape record.
    public int CreateGrape(Grape grape)
    {
        int createdGrapeId = -1;
        try
        {
            const string sql = "INSERT INTO grapes (name, description, amountofstocks) VALUES (@Name, @Description, @AmountOfStocks) RETURNING id";
            createdGrapeId = _connection.ExecuteScalar<int>(sql, new
            {
                Name = grape.Name,
                Description = grape.Description,
                AmountOfStocks = grape.AmountOfStocks
            });
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to create grape: " + ex.Message, ex);
        }
        return createdGrapeId;
    }

    // Updates an existing grape.
    public bool UpdateGrape(Grape grape)
    {
        bool isUpdated = false;
        try
        {
            const string sql = "UPDATE grapes SET name = @Name, description = @Description, amountofstocks = @AmountOfStocks WHERE id = @Id";
            var rowsAffected = _connection.Execute(sql, new
            {
                Id = grape.Id,
                Name = grape.Name,
                Description = grape.Description,
                AmountOfStocks = grape.AmountOfStocks
            });
            isUpdated = rowsAffected > 0;
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to update grape: " + ex.Message, ex);
        }
        return isUpdated;
    }

    // Deletes a grape by id.
    public bool DeleteGrape(int id)
    {
        bool isDeleted = false;
        try
        {
            const string sql = "DELETE FROM grapes WHERE id = @Id";
            var rowsAffected = _connection.Execute(sql, new { Id = id });
            isDeleted = rowsAffected > 0;
        }
        catch (Exception ex)
        {
            throw new Exception("Failed trying to delete grape: " + ex.Message, ex);
        }
        return isDeleted;
    }
}

