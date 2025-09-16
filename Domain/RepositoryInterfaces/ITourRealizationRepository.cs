using System;
using System.Collections.Generic;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.RepositoryInterfaces;

public interface ITourRealizationRepository
{
    List<TourRealization> GetAll();
    TourRealization GetById(int id);
    TourRealization GetByTourIdAndDate(int tourId, DateTime dateTime);
    int GetAvailableSpotsForAlternativeTour(int tourId, DateTime date);
    int GetAvailableSpots(TourRealization realization);
    void SaveAll(List<TourRealization> tourRealizations);
}