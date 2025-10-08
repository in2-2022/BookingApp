using System;
using System.Collections.Generic;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Repository;

public class Injector
{
    private static Dictionary<Type, object> _implementations = new Dictionary<Type, object>
    {
        {typeof(IAccommodationRepository), new AccommodationRepository() },
        {typeof(IReservationRepository), new ReservationRepository() },
        {typeof(IOwnerRatingRepository), new OwnerRatingRepository() },
        {typeof(IGuestRatingRepository), new GuestRatingRepository() },
        {typeof(IUserRepository), new UserRepository() },
        {typeof(IReschedulingRequestRepository) , new ReschedulingRequestRepository()},
        {typeof(IGuestNotificationRepository), new GuestNotificationRepository()},
        {typeof(ITourRepository), new TourRepository() },
        {typeof(IVisitorRepository), new VisitorRepository() },
        {typeof(ITourTrackingRepository), new TourTrackingRepository() },
        {typeof(IGuideRepository), new GuideRepository() },
        {typeof(IOwnerNotificationRepository), new OwnerNotificationRepository()},
        {typeof(IForumRepository), new ForumRepository()},
        {typeof(IForumCommentRepository), new ForumCommentRepository()},
        {typeof(ITourRealizationRepository), new TourRealizationRepository() },
        {typeof(ITourRequestRepository), new TourRequestRepository() },
        {typeof(IComplexTourRequestRepository), new ComplexTourRequestRepository() },
        {typeof(ITourReservationRepository), new TourReservationRepository() },
        {typeof(ITourReviewRepository), new TourReviewRepository() },
        {typeof(ITourNotificationRepository), new TourNotificationRepository() }
    };

    public static T CreateInstance<T>()
    {
        Type type = typeof(T);

        if (_implementations.ContainsKey(type))
        {
            return (T)_implementations[type];
        }

        throw new ArgumentException($"No implementation found for type {type}");
    }
}