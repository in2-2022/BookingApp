using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Serializer;

namespace BookingApp.Repository
{
    public class TouristNotificationRepository : ITouristNotificationRepository
    {
        private const string FilePath = "../../../Resources/Data/touristNotifications.csv";
        private readonly Serializer<TouristNotification> _serializer;
        private List<TouristNotification> _notifications;

        public TouristNotificationRepository() : this(new TourRepository())
        {
        }

        public TouristNotificationRepository(ITourRepository tourRepository)
        {
            _serializer = new Serializer<TouristNotification>();
            _notifications = _serializer.FromCSV(FilePath);
            
            // Poveži RelatedTour na osnovu RelatedTourId
            foreach (var n in _notifications)
            {
                n.RelatedTour = tourRepository.GetById(n.RelatedTourId);
            }
        }

        public List<TouristNotification> GetAll()
        {
            return _notifications.ToList();
        }

        public List<TouristNotification> GetByTouristId(int touristId)
        {
            return _notifications.Where(n => n.TouristId == touristId).ToList();
        }

        public void Add(TouristNotification notification)
        {
            notification.Id = NextId();
            _notifications.Add(notification);
            _serializer.ToCSV(FilePath, _notifications);
        }

        private int NextId()
        {
            return _notifications.Count == 0 ? 1 : _notifications.Max(n => n.Id) + 1;
        }
    }
}