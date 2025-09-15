using System.Collections.Generic;
using BookingApp.Domain.Model;
using BookingApp.Model;

namespace BookingApp.Domain.RepositoryInterfaces;

public interface IForumRepository
{
    List<Forum> GetAll();
    int GetNextId();
    void Save(Forum forum);
    void Update(Forum forum);
    Forum GetById(int id);
}