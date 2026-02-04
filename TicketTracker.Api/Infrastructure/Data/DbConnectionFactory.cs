using Npgsql;
using System.Data;

namespace TicketTracker.Api.Infrastructure.Data;

public sealed class DbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(IConfiguration config)
        => _connectionString = config.GetConnectionString("Default")
           ?? throw new InvalidOperationException("Missing Default connection string.");

    public IDbConnection Create() => new NpgsqlConnection(_connectionString);
}
