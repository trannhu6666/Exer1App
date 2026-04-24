using System.Linq;

namespace DAL
{
    public class UserRepository
    {
        private readonly Exer1DbContext _context;

        public UserRepository()
        {
            _context = new Exer1DbContext();
        }

        public bool CheckLogin(string username, string password)
        {
            return _context.Users.Any(u =>
                u.Username == username &&
                u.Password == password);
        }
    }
}
