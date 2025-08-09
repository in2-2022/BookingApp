using System.Collections.Generic;
using BookingApp.Model;

namespace BookingApp.Domain.RepositoryInterfaces;

public interface IUserRepository
{
    List<User> GetAll();
    User GetById(int id);
    User GetByUsername(string username);
}