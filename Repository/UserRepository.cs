using BookingApp.Model;
using BookingApp.Serializer;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.RepositoryInterfaces;

namespace BookingApp.Repository
{
    public class UserRepository: IUserRepository
    {
        private const string FilePath = "../../../Resources/Data/users.csv";

        private readonly Serializer<User> _serializer;

        private List<User> _users;

        public UserRepository()
        {
            _serializer = new Serializer<User>();
            _users = _serializer.FromCSV(FilePath);
        }

        public List<User> GetAll()
        {
            throw new System.NotImplementedException();
        }

        public User GetByUsername(string username)
        {
            _users = _serializer.FromCSV(FilePath);
            return _users.FirstOrDefault(u => u.Username == username);
        }

        public User GetById(int guestId)
        {
            return _users.FirstOrDefault(u => u.Id == guestId);
        }
        
        public List<User> GetUsers()
        {
            return _serializer.FromCSV(FilePath); 
        }

        public User GetUserById(int userId)
        {
            return _users.FirstOrDefault(u => u.Id == userId);
        }        
    }
}
