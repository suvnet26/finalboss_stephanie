using MySql.Data.MySqlClient;

namespace Hotel.Infrastructure;

public sealed class SqlDbConnection(string connectionString)
{
    public MySqlConnection CreateConnection() => new(connectionString);
}