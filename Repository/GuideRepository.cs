using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using BookingApp.Serializer;

namespace BookingApp.Repository
{
    public class GuideRepository : IGuideRepository
    {
        private const string FilePath = "../../../Resources/Data/guides.csv";

        private readonly Serializer<Guide> _serializer;

        private List<Guide> _guides;

        public Guide GetGuideByUsername(string username)
        {
            return _guides.FirstOrDefault(g => g.Username == username);
        }
    }
}
