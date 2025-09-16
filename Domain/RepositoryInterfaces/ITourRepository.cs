using BookingApp.Model;
using System;
using System.Collections.Generic;

namespace BookingApp.Domain.RepositoryInterfaces
{
    public interface ITourRepository
    {
        List<Tour> GetAll();
        Tour GetByName(string name);
        Tour GetById(int id);
        List<Location> GetLocations();
        List<Language> GetLanguages();
        void AddTour(Tour tour);
        
        List<Tour> GetAlternativeTours(Location location, string name);
        
        List<Tour> SearchTours(
            string? city = null,
            string? country = null,
            double? maxDurationInHours = null,
            Language? language = null,
            int? requestedGroupSize = null);
        
        void Update(Tour updatedTour);
        void Close(int tourId);
        List<Tour> GetToursByLocation(Location location);
       
    }
}