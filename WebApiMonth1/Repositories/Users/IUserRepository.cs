using WebApiMonth1.Models;

namespace WebApiMonth1.Repositories.Users
{
    public interface IUserRepository
    {
        public User LoginUser (string username, string password);
        public bool RegisterUser(string email,string name ,string username, string password);
        public User GetUser(int userId, string username , string password);
        public User GetUserByEmail(string email);
        public User GetUserByUsername(string username);
        public User GetUserById(int userId);
    }
}
