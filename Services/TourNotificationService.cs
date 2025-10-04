using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using BookingApp.Services.Dtos;

namespace BookingApp.Services
{
    public class TourNotificationService
    {
        private readonly ITourNotificationRepository _repository;
        private readonly TourService _tourService;

        public TourNotificationService()
        {
            _repository = Injector.CreateInstance<ITourNotificationRepository>();
            _tourService = new TourService();
        }

        public List<TourNotification> GetAll()
        {
            return _repository.GetAll();
        }

        public TourNotification GetById(int id)
        {
            return _repository.GetById(id);
        }

        public TourNotification GetByTourId(int tourId)
        {
            return _repository.GetAll().FirstOrDefault(n => n.TourId == tourId);
        }

        public List<TourNotification> GetByUserId(int userId)
        {
            return _repository.GetAll()
                .Where(n => n.UsersToNotify.Contains(userId))
                .ToList();
        }

        public List<TourNotificationDto> GetNotificationDetailsForUser(int userId)
        {
            var notifications = GetByUserId(userId);
            var notificationDtos = new List<TourNotificationDto>();

            foreach (var notification in notifications)
            {
                var tour = _tourService.GetById(notification.TourId);
                if (tour != null)
                {
                    var dto = new TourNotificationDto
                    {
                        NotificationId = notification.Id,
                        TourId = tour.Id,
                        TourName = tour.Name,
                        Location = tour.Location.FullLocation,
                        Description = tour.Description,
                        SelectedStartTime = tour.StartDateTime.FirstOrDefault(),
                        DurationInHours = tour.DurationInHours,
                        Language = tour.Language.ToString(),
                        IsRead = false
                    };
                    notificationDtos.Add(dto);
                }
            }

            return notificationDtos;
        }

        public void SendTourAcceptedNotification(int touristId, int tourId, DateTime selectedTime)
        {
            var notification = GetByTourId(tourId);

            if (notification == null)
            {
                notification = new TourNotification(tourId);
                notification.UsersToNotify.Add(touristId);
                _repository.Add(notification);
            }
            else
            {
                if (!notification.UsersToNotify.Contains(touristId))
                {
                    notification.UsersToNotify.Add(touristId);
                    _repository.Update(notification);
                }
            }
        }

        public void NotifyTouristOfAcceptedTour(int touristId, Tour tour, DateTime selectedTime)
        {
            SendTourAcceptedNotification(touristId, tour.Id, selectedTime);
        }

        public bool HasNotificationForTour(int userId, int tourId)
        {
            var notification = GetByTourId(tourId);
            return notification != null && notification.UsersToNotify.Contains(userId);
        }

        public void RemoveNotification(int tourId, int userId)
        {
            var notification = GetByTourId(tourId);
            if (notification != null && notification.UsersToNotify.Contains(userId))
            {
                notification.UsersToNotify.Remove(userId);
                
                if (notification.UsersToNotify.Count == 0)
                {
                    _repository.Delete(notification);
                }
                else
                {
                    _repository.Update(notification);
                }
            }
        }

        public void ClearNotificationsForUser(int userId)
        {
            var notifications = GetByUserId(userId);
            foreach (var notification in notifications)
            {
                RemoveNotification(notification.TourId, userId);
            }
        }

        public int GetUnreadNotificationCount(int userId)
        {
            return GetByUserId(userId).Count;
        }
    }
}