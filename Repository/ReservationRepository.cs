using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository
{
    public class ReservationRepository 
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
        private List<Reservation> GetReservationsForAccommodation(int accommodationId)
        {
            return _reservations.Where(r => r.AccommodationId == accommodationId).ToList();
        }

        // Proveri da li je zadati opseg slobodan (nema preklapanja sa postojećim rezervacijama)
        private bool IsDateRangeAvailable(int accommodationId, DateTime startDate, int nights)
        {
            var endDate = startDate.AddDays(nights);

            var reservations = GetReservationsForAccommodation(accommodationId);

            foreach (var res in reservations)
            {
                var resStart = res.CheckInDate;
                var resEnd = res.CheckOutDate;

                // Provera preklapanja
                // Ako postoji preklapanje, onda nije slobodno
                if (startDate < resEnd && endDate > resStart)
                {
                    return false;
                }
            }
            return true;
        }

        // Pronađi dostupne početne datume unutar opsega (from-to) za zadati broj noći
        public List<DateTime> FindAvailableStartDates(int accommodationId, DateTime from, DateTime to, int nights)
        {
            List<DateTime> availableDates = new List<DateTime>();

            // Prolazimo kroz svaki dan od from do (to - nights + 1)
            DateTime current = from;

            // zadnji dan kada može početi rezervacija je to - nights
            var lastPossibleStart = to.AddDays(-nights + 1);

            while (current <= lastPossibleStart)
            {
                if (IsDateRangeAvailable(accommodationId, current, nights))
                {
                    availableDates.Add(current);
                }
                current = current.AddDays(1);
            }

            return availableDates;
        }
    }
}

