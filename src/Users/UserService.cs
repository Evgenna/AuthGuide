namespace AuthGuide.Users
{
    public class UserService
    {
        public User Get(string login, string password)
        {
            return new User(login);
        }
        public User Create(User user)
        {
            return user;
        }
        public void Delete(User user)
        {
            
        }
        public User Update(User user)
        {
            return user;
        }
    }
}