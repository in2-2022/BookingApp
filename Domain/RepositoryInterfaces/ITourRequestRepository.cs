using System.Collections.Generic;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.RepositoryInterfaces;

public interface ITourRequestRepository
{
    List<TourRequest> GetAll();
    TourRequest GetById(int id);
    List<TourRequest> GetByTouristId(int touristId);
    List<TourRequest> GetByStatus(TourRequestStatus status);
    void Add(TourRequest request);
    void Update(TourRequest request);
    void Delete(TourRequest request);
}