using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.RepositoryInterfaces
{
    internal interface IVisitorRepository
    {
        List<Visitor> GetAll();
        Visitor GetByName(string name);
        Visitor GetById(int id);
        int NextId();
        Visitor Save(Visitor visitor);
        List<Visitor> GetAllByIds(List<int> ids);
    }
}