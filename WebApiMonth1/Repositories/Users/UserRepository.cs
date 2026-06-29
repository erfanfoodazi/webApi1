using WebApiMonth1.ApplcationDbContext;
using WebApiMonth1.Models;

namespace WebApiMonth1.Repositories.Users
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        public User GetUser(int userId, string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);

            if (user == null)
                throw new Exception("User not found");

            if (user.UserName != username || user.Password != password)
                throw new Exception("user name or password is not true!");

            return user;


        }

        public User GetUserByEmail(string email)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email.Equals(email));

            if (user == null)
                throw new Exception("user not found");

            return user;
        }

        public User GetUserById(int userId)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id.Equals(userId));

            if (user == null)
                throw new Exception("user not found");

            return user;
        }

        public User GetUserByUsername(string username)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserName.Equals(username));

            if (user == null)
                throw new Exception("user not found");

            return user;
        }

        public User LoginUser(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserName == username);

            if (user == null)
                throw new Exception("User not found");

            if (!user.Password.Equals(password))
                throw new Exception("password is not match");

            return user;
        }

        public bool RegisterUser(string email, string name, string username, string password)
        {
            var user = new User
            {
                Email = email,
                Name = name,
                UserName = username,
                Password = password
            };

            var allUsers = _context.Users.ToList();

            foreach (var dbUser in allUsers)
            {
                if (email == dbUser.Email || username == dbUser.UserName)
                {
                    throw new Exception("This email or username exist");
                }
            }

            var result = _context.Users.Add(user);
            _context.SaveChanges();

            return true;
        }
    }
}
