using System.Collections.Generic;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;

namespace BookingApp.Services
{
    public class TouristNotificationService
    {
        private readonly ITouristNotificationRepository _repository;

        public TouristNotificationService()
        {
            _repository = Injector.CreateInstance<ITouristNotificationRepository>();
        }

        public List<TouristNotification> GetByTouristId(int touristId)
        {
            return _repository.GetByTouristId(touristId);
        }

        public void NotifyForNewTour(int touristId, Tour newTour)
        {
            var notification = new TouristNotification
            {
                TouristId = touristId,
                RelatedTour = newTour,
                RelatedTourId = newTour.Id,
                Message = $"A new tour matching your interests is available: {newTour.Location.City}, {newTour.Location.Country} ({newTour.Language})"
            };

            _repository.Add(notification);
        }
    }
}