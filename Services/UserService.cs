using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using System.Collections.Generic;

namespace BookingApp.Services
{
    public class UserService : IUserRepository
    {
        private readonly IUserRepository _userRepository;

        public UserService()
        {
            _userRepository = Injector.CreateInstance<IUserRepository>();
        }

        public User GetByUsername(string username)
        {
            return _userRepository.GetByUsername(username);
        }

        public List<User> GetUsers()
        {
            return _userRepository.GetUsers();
        }

        public User GetUserById(int userId)
        {
            return _userRepository.GetUserById(userId);
        }
    }
}