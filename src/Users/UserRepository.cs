using AuthGuide.Database;

namespace AuthGuide.Users
{
    public class UsersRepository(Executor executor)
    {
        private readonly Executor _executor = executor;

        public bool Verify(User user)
        {
            string query = """
                SELECT
                    username, password_hash
                FROM User
                WHERE username = @username
            """;

            List<User> result = _executor.Query(
                query,
                reader => new User(
                    reader.GetString(0)
                ),
                ("username", user.Login)
            );

            return result[0] is not null;
        }

        public User Create(User user)
        {
            string query = """
                INSERT INTO User(login) VALUES (@username)
            """;

            _executor.Execute(
                query,
                ("username", user.Login)
            );

            return user;
        }
    }
}