using BookingApp.Domain.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.RepositoryInterfaces
{
    internal interface ITourRequestRepository
    {
        List<TourRequest> GetAll();
        List<TourRequest> GetAllApprovable();

        List<TourRequest> GetAllByLocation(string location);

        List<TourRequest> GetAllByLanguage(int language);

        List<TourRequest> GetAllByNumberOfTourists(int numberOfTourists);

        List<TourRequest> GetAllByDate(DateTime first, DateTime last);

        List<TourRequest> GetAllByUserId(int userId);
      
        List<TourRequest> GetAllByYear(int year);

        TourRequest GetById(int id);

        List<DateTime> GetAllApprovedDates();

        void Approve(int id);

        void PutOnHold(int id);

        void Invalidate(int id);

        TourRequest Save(TourRequest request);

        int NextId();
    }
}