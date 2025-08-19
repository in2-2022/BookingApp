using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Repository;
using System;
using System.Collections.Generic;

public class Injector
{
    private static Dictionary<Type, object> _implementations = new Dictionary<Type, object>
    {

        { typeof(IUserRepository), new UserRepository() },
        { typeof(ITourRepository), new TourRepository() },
        { typeof(IVisitorRepository), new VisitorRepository() },
        { typeof(ITourTrackingRepository), new TourTrackingRepository() },
        { typeof(IGuideRepository), new GuideRepository() },
       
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
