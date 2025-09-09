using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using BookingApp.Serializer;

namespace BookingApp.Repository
{
    public class VisitorRepository : IVisitorRepository
    {
        private const string FilePath = "../../../Resources/Data/visitors.csv";

        private readonly Serializer<Visitor> _serializer;

        private List<Visitor> _visitors;

        public VisitorRepository()
        {
            _serializer = new Serializer<Visitor>();
            _visitors = _serializer.FromCSV(FilePath);
        }

        public List<Visitor> GetAll()
        {
            _visitors = _serializer.FromCSV(FilePath);
            return _visitors;
        }

        public Visitor GetByName(string name)
        {
            _visitors = _serializer.FromCSV(FilePath);
            return _visitors.FirstOrDefault(u => u.Name == name);
        }

        public Visitor GetById(int id)
        {
            _visitors = _serializer.FromCSV(FilePath);
            return _visitors.FirstOrDefault(u => u.Id == id);
        }

        public int NextId()
        {
            _visitors = _serializer.FromCSV(FilePath);
            if (_visitors.Count < 1)
            {
                return 1;
            }
            return _visitors.Max(r => r.Id) + 1;
        }

        public Visitor Save(Visitor visitor)
        {
            visitor.Id = NextId();
            _visitors = _serializer.FromCSV(FilePath);
            _visitors.Add(visitor);
            _serializer.ToCSV(FilePath, _visitors);
            return visitor;
        }

        public List<Visitor> GetAllByIds(List<int> ids)
        {
            var allVisitors = GetAll();

            var filteredVisitors = allVisitors.Where(visitor => ids.Contains(visitor.Id)).ToList();

            return filteredVisitors;
        }
    }
}
