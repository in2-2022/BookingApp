using System.Collections.Generic;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;

namespace BookingApp.Services;

public class UserService
{
    private readonly IUserRepository _userRepo;
    
    public UserService()
    {
        _userRepo = Injector.CreateInstance<IUserRepository>();;
    }
    
    public List<User> GetAll()
    {
        return _userRepo.GetAll();
    }

    
    public string GetGuestNameById(int guestId)
    {
        var user = _userRepo.GetById(guestId);
        return user != null ? user.Username : string.Empty; 
    }
    

    
}