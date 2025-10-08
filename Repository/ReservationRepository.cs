using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Services.Dtos;

namespace BookingApp.Repository
{
    public class ReservationRepository: IReservationRepository
    {
        //private readonly string FilePath = "Resources/Data/reservations.csv";
        private readonly string FilePath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Resources\Data\reservations.csv"));

        private List<Reservation> _reservations;
        private readonly Serializer<Reservation> _serializer;

        public ReservationRepository()
        {
            _serializer = new Serializer<Reservation>();
            _reservations = _serializer.FromCSV(FilePath);
        }

        public List<Reservation> GetAll()
        {
            return _reservations;
        }

        public void Save(Reservation reservation)
        {
            _reservations.Add(reservation);
            _serializer.ToCSV(FilePath, _reservations);

            // Osvježavanje liste rezervacija nakon dodavanja nove
            _reservations = _serializer.FromCSV(FilePath);
        }

        // Vrati sledeći slobodan ID
        public int GetNextId()
        {
            if (_reservations.Count == 0)
                return 1;

            return _reservations.Max(r => r.Id) + 1;
        }

        // Vrati listu rezervacija za određeni smeštaj
        public List<Reservation> GetReservationsForAccommodation(int accommodationId)
        {
            return _reservations.Where(r => r.AccommodationId == accommodationId).ToList();
        }
        
        
        public List<Reservation> GetByGuestId(int guestId)
        {
            return _reservations.Where(r => r.GuestId == guestId).ToList();
        }

        public Reservation GetById(int id)
        {
            return _reservations.FirstOrDefault(r => r.Id == id);
        }

        public void Update(Reservation reservation)
        {
            _reservations = _serializer.FromCSV(FilePath);
            var index = _reservations.FindIndex(r => r.Id == reservation.Id);
            if (index >= 0)
                _reservations[index] = reservation;
            _serializer.ToCSV(FilePath, _reservations);
        }
        //statistika month⬇️
        public Dictionary<string, AccommodationStatisticMonthDto> GetReservationStatisticsByMonth(int accommodationId, int year)
        {
            var result = new Dictionary<string, AccommodationStatisticMonthDto>();

            // filtriraj po AccommodationId i godini
            var reservationsForAccommodation = _reservations
                .Where(r => r.AccommodationId == accommodationId && r.CheckInDate.Year == year)
                .ToList();

            foreach (var reservation in reservationsForAccommodation)
            {
                // Parsiranje meseca direktno iz datuma
                int monthNumber = reservation.CheckInDate.Month; // 1 = January, 2 = February, ...
                string monthName = CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(monthNumber);

                if (!result.ContainsKey(monthName))
                {
                    result[monthName] = new AccommodationStatisticMonthDto(0, 0, 0, monthName, 0, false);
                }

                result[monthName].TotalReservations++;

                if (reservation.IsCanceled)
                    result[monthName].CancelledReservations++;

                if (reservation.HasDateChangeRequest)
                    result[monthName].MovedReservations++;
            }

            return result;
        }

        public int GetTotalReservationsMonth(int accommodationId, int year, string monthName)
        {
            var stats = GetReservationStatisticsByMonth(accommodationId, year);
            return stats.ContainsKey(monthName) ? stats[monthName].TotalReservations : 0;
        }

        public int GetCancelledReservationsMonth(int accommodationId, int year, string monthName)
        {
            var stats = GetReservationStatisticsByMonth(accommodationId, year);
            return stats.ContainsKey(monthName) ? stats[monthName].CancelledReservations : 0;
        }

        public int GetMovedReservationsMonth(int accommodationId, int year, string monthName)
        {
            var stats = GetReservationStatisticsByMonth(accommodationId, year);
            return stats.ContainsKey(monthName) ? stats[monthName].MovedReservations : 0;
        }
        
        //statistika year
        public Dictionary<int, AccommodationYearStatisticDto> GetReservationStatisticsByYear(int accommodationId)
        {
            var result = new Dictionary<int, AccommodationYearStatisticDto>();

            // filtriraj po AccommodationId
            var reservationsForAccommodation = _reservations
                .Where(r => r.AccommodationId == accommodationId)
                .ToList();

            foreach (var reservation in reservationsForAccommodation)
            {
                int year = reservation.CheckInDate.Year;

                if (!result.ContainsKey(year))
                {
                    result[year] = new AccommodationYearStatisticDto(year, 0,0,0, 0, false);
                }

                result[year].TotalReservations++;

                if (reservation.IsCanceled)
                    result[year].CancelledReservations++;

                if (reservation.HasDateChangeRequest)
                    result[year].MovedReservations++;
            }

            return result;
        }

        public int GetTotalReservationsYear(int accommodationId, int year)
        {
            var stats = GetReservationStatisticsByYear(accommodationId);
            return stats.ContainsKey(year) ? stats[year].TotalReservations : 0;
        }

        public int GetCancelledReservationsYear(int accommodationId, int year)
        {
            var stats = GetReservationStatisticsByYear(accommodationId);
            return stats.ContainsKey(year) ? stats[year].CancelledReservations : 0;
        }

        public int GetMovedReservationsYear(int accommodationId, int year)
        {
            var stats = GetReservationStatisticsByYear(accommodationId);
            return stats.ContainsKey(year) ? stats[year].MovedReservations : 0;
        }
        
        // TRAJANJE REZERVACIJA (MONTH)
        public int GetReservationDurationMonth(int accommodationId, int year, string monthName)
        {
            var monthNumber = DateTime.ParseExact(monthName, "MMMM", CultureInfo.InvariantCulture).Month;

            return _reservations
                .Where(r => r.AccommodationId == accommodationId
                            && r.CheckInDate.Year == year
                            && r.CheckInDate.Month == monthNumber
                            && !r.IsCanceled) // brojimo samo realizovane
                .Sum(r => (r.CheckOutDate - r.CheckInDate).Days);
        }

        // TRAJANJE REZERVACIJA (YEAR)
        public int GetReservationDurationYear(int accommodationId, int year)
        {
            var reservations = _reservations
                .Where(r => r.AccommodationId == accommodationId 
                            && !r.IsCanceled
                            && (r.CheckInDate.Year <= year && r.CheckOutDate.Year >= year));

            var occupiedDays = new HashSet<DateTime>();

            foreach (var r in reservations)
            {
                DateTime start = r.CheckInDate.Year < year ? new DateTime(year, 1, 1) : r.CheckInDate.Date;
                DateTime end = r.CheckOutDate.Year > year ? new DateTime(year, 12, 31) : r.CheckOutDate.Date;

                for (var day = start; day < end; day = day.AddDays(1))
                {
                    occupiedDays.Add(day);
                }
            }

            return occupiedDays.Count;
        }

        

        
        
    }
}

