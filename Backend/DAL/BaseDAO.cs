using Dapper;
using Npgsql;
namespace Backend.DAL;

public abstract class BaseDAO
{
    static BaseDAO()
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;
    }

    protected string _connectionstring;
    protected NpgsqlConnection _connection = null!;

    protected BaseDAO(string connectionstring) => _connectionstring = connectionstring;

    protected NpgsqlConnection CreateConnection() => _connection = new NpgsqlConnection(_connectionstring);
}