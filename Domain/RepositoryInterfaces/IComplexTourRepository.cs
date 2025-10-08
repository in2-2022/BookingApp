using System.Collections.Generic;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.RepositoryInterfaces
{
    public interface IComplexTourRequestRepository
    {
        List<ComplexTourRequest> GetAll();
        ComplexTourRequest GetById(int id);
        List<ComplexTourRequest> GetByTouristId(int touristId);
        List<ComplexTourRequest> GetByStatus(TourRequestStatus status);
        void Add(ComplexTourRequest request);
        void Update(ComplexTourRequest request);
        void Delete(ComplexTourRequest request);
    }
}