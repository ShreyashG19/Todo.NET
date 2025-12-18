using Microsoft.Data.SqlClient;

namespace backend.Data;


public class DbConnectionFactory
{
    private readonly string _dbConnectionString;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _dbConnectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_dbConnectionString);
    }

}