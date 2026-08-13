using Npgsql;

namespace AuthGuide.Database
{
    public class Executor(Connection connection)
    {
        private readonly Connection _connection = connection;

        public int Execute(string query, params (string Name, object Value)[] parameters)
        {
            using var connection = _connection.CreateConnection();

            connection.Open();

            using var command = new NpgsqlCommand(query, connection);

            foreach (var (name, value) in parameters)
            {
                command.Parameters.AddWithValue(name, value);
            }

            return command.ExecuteNonQuery();
        }

        public List<T> Query<T>(
            string query,
            Func<NpgsqlDataReader, T> mapper,
            params (string Name, object Value)[] parameters
        )
        {
            using var connection = _connection.CreateConnection();

            connection.Open();

            using var command = new NpgsqlCommand(query, connection);

            foreach (var (name, value) in parameters)
            {
                command.Parameters.AddWithValue(name, value);
            }

            using var reader = command.ExecuteReader();

            var result = new List<T>();

            while (reader.Read())
            {
                result.Add(mapper(reader));
            }

            return result;
        }
    }
}