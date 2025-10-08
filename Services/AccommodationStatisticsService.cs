using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using BookingApp.Services.Dtos;

namespace BookingApp.Services;

public class AccommodationStatisticsService
{
    private readonly IReservationRepository _reservationRepo;
    private readonly IAccommodationRepository _accommodationRepo;

    public AccommodationStatisticsService()
    {
        _reservationRepo = Injector.CreateInstance<IReservationRepository>();
        _accommodationRepo = Injector.CreateInstance<IAccommodationRepository>();
    }
    
    // ------------------ Month statistics ------------------
    public Dictionary<string, AccommodationStatisticMonthDto> GetReservationStatisticsByMonth(int accommodationId, int year)
    {
        return _reservationRepo.GetReservationStatisticsByMonth(accommodationId, year);
    }

    public double GetOccupancyRateMonth(int accommodationId, int year, string monthName)
    {
        var monthNumber = DateTime.ParseExact(monthName, "MMMM", CultureInfo.InvariantCulture).Month;
        var monthStart = new DateTime(year, monthNumber, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);

        var reservations = _reservationRepo.GetReservationsForAccommodation(accommodationId)
            .Where(r => !r.IsCanceled);

        int reservedDays = CountOccupiedDays(reservations, monthStart, monthEnd);
        int totalDays = DateTime.DaysInMonth(year, monthNumber);

        return (double)reservedDays / totalDays * 100;
    }

    private int CountOccupiedDays(IEnumerable<Reservation> reservations, DateTime periodStart, DateTime periodEnd)
    {
        var occupiedDays = new HashSet<DateTime>();

        foreach (var r in reservations)
        {
            if (r.CheckOutDate < periodStart || r.CheckInDate > periodEnd) continue;

            DateTime start = r.CheckInDate < periodStart ? periodStart : r.CheckInDate.Date;
            DateTime end = r.CheckOutDate > periodEnd ? periodEnd : r.CheckOutDate.Date;

            for (var day = start; day < end; day = day.AddDays(1))
                occupiedDays.Add(day);
        }

        return occupiedDays.Count;
    }

    // ------------------ Year statistics ------------------
    public Dictionary<int, AccommodationYearStatisticDto> GetReservationStatisticsByYear(int accommodationId)
    {
        return _reservationRepo.GetReservationStatisticsByYear(accommodationId);
    }
    public double GetOccupancyRateYear(int accommodationId, int year)
    {
        var reservations = _reservationRepo.GetReservationsForAccommodation(accommodationId)
            .Where(r => !r.IsCanceled);

        int reservedDays = CountOccupiedDays(reservations, 
            new DateTime(year, 1, 1),
            new DateTime(year, 12, 31));
        int totalDays = DateTime.IsLeapYear(year) ? 366 : 365;

        return (double)reservedDays / totalDays * 100;
    }

    
    // ------------------ Suggestions ------------------
    
    public bool IsMostPopularAccommodation(int ownerId, int accommodationId)
    {
        var mostPopular = GetMostPopularLocation(ownerId);
        return mostPopular != null && mostPopular.AccommodationId == accommodationId;
    }

    public bool IsLeastPopularAccommodation(int ownerId, int accommodationId)
    {
        var leastPopular = GetLeastPopularLocation(ownerId);
        return leastPopular != null && leastPopular.AccommodationId == accommodationId;
    }
    
    public LocationStatisticsDto GetMostPopularLocation(int ownerId)
    {
        var ownerAccommodations = _accommodationRepo.GetAllByOwnerId(ownerId);
        if (!ownerAccommodations.Any())
            return null;

        DateTime lastMonth = DateTime.Now.AddMonths(-1);

        var best = ownerAccommodations
            .Select(acc =>
            {
                var reservations = _reservationRepo.GetAll()
                    .Where(r => r.AccommodationId == acc.Id && !acc.IsDeleted && r.CheckInDate >= lastMonth)
                    .ToList();

                double occupancyRatio = reservations.Any()
                    ? reservations.Average(r => (double)r.NumberOfGuests / acc.MaxGuestsNumber) * 100
                    : 0;

                return new LocationStatisticsDto
                {
                    AccommodationId = acc.Id,
                    Location = $"{acc.City}, {acc.Country}",
                    ReservationsCount = reservations.Count,
                    OccupancyPercentage = occupancyRatio
                };
            })
            .OrderByDescending(dto => dto.ReservationsCount)
            .ThenByDescending(dto => dto.OccupancyPercentage)
            .FirstOrDefault();

        return best;
    }

    public LocationStatisticsDto GetLeastPopularLocation(int ownerId)
    {
        var ownerAccommodations = _accommodationRepo.GetAllByOwnerId(ownerId);
        if (!ownerAccommodations.Any())
            return null;

        DateTime lastMonth = DateTime.Now.AddMonths(-1);

        var worst = ownerAccommodations
            .Select(acc =>
            {
                var reservations = _reservationRepo.GetAll()
                    .Where(r => r.AccommodationId == acc.Id && !acc.IsDeleted && r.CheckInDate >= lastMonth)
                    .ToList();

                double occupancyRatio = reservations.Any()
                    ? reservations.Average(r => (double)r.NumberOfGuests / acc.MaxGuestsNumber) * 100
                    : 0;

                return new LocationStatisticsDto
                {
                    AccommodationId = acc.Id,
                    Location = $"{acc.City}, {acc.Country}",
                    ReservationsCount = reservations.Count,
                    OccupancyPercentage = occupancyRatio
                };
            })
            .OrderBy(dto => dto.ReservationsCount)
            .ThenBy(dto => dto.OccupancyPercentage)
            .FirstOrDefault();

        return worst;
    }



}
