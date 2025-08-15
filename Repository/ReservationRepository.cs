using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.RepositoryInterfaces;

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
            var existing = GetById(reservation.Id);
            if (existing != null)
            {
                var index = _reservations.IndexOf(existing);
                _reservations[index] = reservation;
                _reservations.RemoveAt(index);
                _reservations.Insert(index, reservation);
                _reservations = _serializer.FromCSV(FilePath);
            }
        }

        
        
    }
}

