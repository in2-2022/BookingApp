using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using BookingApp.Serializer;

namespace BookingApp.Repository;

public class OwnerRatingRepository: IOwnerRatingRepository
{
    private readonly Serializer<OwnerRating> _serializer;
    private const string FilePath = "../../../Resources/Data/ownerRating.csv";
    private List<OwnerRating> _ownerRatings;

    public OwnerRatingRepository()
    {
        _serializer = new Serializer<OwnerRating>();
        _ownerRatings = _serializer.FromCSV(FilePath);
    }
    public void Save(OwnerRating rating)
    {
        _ownerRatings.Add(rating);
        _serializer.ToCSV(FilePath, _ownerRatings);
    }
    
    public List<OwnerRating> GetAll()
    {
        //return _serializer.FromCSV(FilePath);
        
        try
        {
            var ratings = _serializer.FromCSV(FilePath);
            return ratings ?? new List<OwnerRating>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading owner ratings: {ex.Message}");
            return new List<OwnerRating>();
        }

    }
    
    public List<OwnerRating> GetAllForOwner(int ownerId)
    {
        return _ownerRatings.Where(r => r.OwnerId == ownerId).ToList();
    }

    public List<OwnerRating> GetAllForGuest(int guestId)
    {
        return _ownerRatings.Where(r => r.GuestId == guestId).ToList();
    }

    public int GetNextId()
    {
        if (_ownerRatings.Count == 0)
        {
            return 1;
        }
        return _ownerRatings.Max(r => r.Id) + 1;
    }
    
    public List<OwnerRating> GetByOwnerId(int ownerId)
    {
        return _ownerRatings.Where(r => r.OwnerId == ownerId).ToList();
    }
    
}