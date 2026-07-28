using Npgsql;

namespace Brasileirao.Infrastructure.Configuration;

public static class PostgresConfiguration
{
    private const string Host = "postgres";
    private const int Port = 5432;
    private const string Database = "brasileirao";
    private const string Username = "postgres";

    public static string CreateConnectionString(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("POSTGRES_PASSWORD não foi configurada.");

        return new NpgsqlConnectionStringBuilder
        {
            Host = Host,
            Port = Port,
            Database = Database,
            Username = Username,
            Password = password
        }.ConnectionString;
    }
}
