using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class VisitorService : IVisitorRepository
    {
        private readonly IVisitorRepository _visitorRepository;

        public VisitorService()
        {
            _visitorRepository = Injector.CreateInstance<IVisitorRepository>();
        }

        public List<Visitor> GetAll()
        {
            return _visitorRepository.GetAll();
        }

      /*  public List<Visitor> GetAllByIds(List<int> ids)
        {
            return _visitorRepository.GetAllByIds(ids);
        }
        */
        public List<Visitor> GetAllByIds(List<int> visitorIds)
        {
            if (visitorIds == null || visitorIds.Count == 0)
                return new List<Visitor>();
    
            var allVisitors = GetAll();
            return allVisitors.Where(v => visitorIds.Contains(v.Id)).ToList();
        }

        public Visitor GetByName(string name)
        {
            return _visitorRepository.GetByName(name);
        }

        public Visitor GetById(int id)
        {
            return _visitorRepository.GetById(id);
        }

        public int NextId()
        {
            return _visitorRepository.NextId();
        }

        public Visitor Save(Visitor visitor)
        {
            return _visitorRepository.Save(visitor);
        }
    }
}