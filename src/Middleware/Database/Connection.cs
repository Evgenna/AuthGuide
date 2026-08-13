using Npgsql;

namespace AuthGuide.Database
{
    public class Connection(IConfiguration configuration)
    {
        private readonly string _connectionString = configuration.GetConnectionString("Postgres")!;

        public NpgsqlConnection CreateConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }
    }
}