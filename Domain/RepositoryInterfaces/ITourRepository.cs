using BookingApp.Model;
using System;
using System.Collections.Generic;

namespace BookingApp.Domain.RepositoryInterfaces
{
    internal interface ITourRepository
    {
        List<Tour> GetAll();
        Tour GetByName(string name);
        Tour GetById(int id);
        List<Tour> GetAlternativeTours(Location location, string name);
        List<Location> GetLocations();
        List<Language> GetLanguages();
        void AddTour(Tour tour);
    }
}
