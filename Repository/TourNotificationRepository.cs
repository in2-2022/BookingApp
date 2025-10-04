using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Serializer;

namespace BookingApp.Repository
{
    public class TourNotificationRepository : ITourNotificationRepository
    {
        private const string FilePath = "../../../Resources/Data/tourNotifications.csv";
        private readonly Serializer<TourNotification> _serializer;
        private List<TourNotification> _notifications;

        public TourNotificationRepository()
        {
            _serializer = new Serializer<TourNotification>();
            _notifications = _serializer.FromCSV(FilePath);
        }

        public List<TourNotification> GetAll()
        {
            return _notifications;
        }

        public TourNotification GetById(int id)
        {
            return _notifications.FirstOrDefault(n => n.Id == id);
        }

        public void Add(TourNotification notification)
        {
            notification.Id = NextId();
            _notifications.Add(notification);
            _serializer.ToCSV(FilePath, _notifications);
        }

        public void Update(TourNotification notification)
        {
            var existing = GetById(notification.Id);
            if (existing != null)
            {
                existing.TourId = notification.TourId;
                existing.UsersToNotify = notification.UsersToNotify;
                _serializer.ToCSV(FilePath, _notifications);
            }
        }

        public void Delete(TourNotification notification)
        {
            _notifications.Remove(notification);
            _serializer.ToCSV(FilePath, _notifications);
        }

        private int NextId()
        {
            return _notifications.Count == 0 ? 1 : _notifications.Max(n => n.Id) + 1;
        }
    }
}