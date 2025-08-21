using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using System;
using System.Collections.Generic;

namespace BookingApp.Services
{
    public class TourService : ITourRepository
    {
        private readonly ITourRepository _tourRepository;

        public TourService()
        {
            _tourRepository = Injector.CreateInstance<ITourRepository>();
        }

        public List<Tour> GetAll()
        {
            return _tourRepository.GetAll();
        }

        public Tour GetByName(string name)
        {
            return _tourRepository.GetByName(name);
        }

        public Tour GetById(int id)
        {
            return _tourRepository.GetById(id);
        }

        public List<Tour> GetAlternativeTours(Location location, string name)
        {
            return _tourRepository.GetAlternativeTours(location, name);
        }


        public List<Location> GetLocations()
        {
            return _tourRepository.GetLocations();
        }

        public List<Language> GetLanguages()
        {
            return _tourRepository.GetLanguages();
        }

        public void AddTour(Tour tour)
        {
            _tourRepository.AddTour(tour);
        }

        
    }
}

