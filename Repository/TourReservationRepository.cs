using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using BookingApp.Serializer;

namespace BookingApp.Repository;

public class TourReservationRepository : ITourReservationRepository
{
   private const string FilePath = "../../../Resources/Data/tour-reservations.csv";

		private readonly Serializer<TourReservation> _serializer;

		private List<TourReservation> _reservations;

		public TourReservationRepository()
		{
			_serializer = new Serializer<TourReservation>();
			_reservations = _serializer.FromCSV(FilePath);
		}

		public List<TourReservation> GetAll()
		{
			_reservations = _serializer.FromCSV(FilePath);
			return _reservations;
		}

		public TourReservation GetById(int id)
		{
			_reservations = _serializer.FromCSV(FilePath);
			return _reservations.FirstOrDefault(u => u.Id == id);
		}

		public List<TourReservation> GetAllByRealizationId(int realizationId)
		{
			_reservations = _serializer.FromCSV(FilePath);
			return _reservations.FindAll(u => u.TourRealizationId == realizationId);
		}

		public TourReservation Save(TourReservation reservation)
		{
			reservation.Id = NextId();
			_reservations = _serializer.FromCSV(FilePath);
			_reservations.Add(reservation);
			_serializer.ToCSV(FilePath, _reservations);
			return reservation;
		}

		public int NextId()
		{
			_reservations = _serializer.FromCSV(FilePath);
			if (_reservations.Count < 1)
			{
				return 1;
			}
			return _reservations.Max(r => r.Id) + 1;
		}

		public void Delete(TourReservation reservation)
		{
			_reservations = _serializer.FromCSV(FilePath);
			TourReservation found = _reservations.Find(r => r.Id == reservation.Id);
			_reservations.Remove(found);
			_serializer.ToCSV(FilePath, _reservations);
		}

        public void DeleteAllByRealizationId(int realizationId)
        {
            _reservations = _serializer.FromCSV(FilePath);
            _reservations.RemoveAll(u => u.TourRealizationId == realizationId);
            _serializer.ToCSV(FilePath, _reservations);
        }

        public TourReservation Update(TourReservation reservation)
		{
			_reservations = _serializer.FromCSV(FilePath);
			TourReservation current = _reservations.Find(r => r.Id == reservation.Id);
			int index = _reservations.IndexOf(current);
			_reservations.Remove(current);
			_reservations.Insert(index, reservation); // keep ascending order of ids in file 
			_serializer.ToCSV(FilePath, _reservations);
			return reservation;
		}
        
		public void CancelReservation(int reservationId)
		{
			// Pronađi rezervaciju
			var reservation = _reservations.FirstOrDefault(r => r.Id == reservationId);

			if (reservation == null)
				throw new Exception("Rezervacija sa datim ID-jem ne postoji.");

			// Proveri da li je već otkazana
			if (reservation.Status == "Cancelled")
				return;

			// Promeni status rezervacije
			reservation.Status = "Cancelled";

			// Vraćanje slobodnih mesta na turi
			var tourRepo = new TourRepository(); // možeš koristiti DI ako postoji
			var tour = tourRepo.GetById(reservation.TourRealizationId);

			if (tour != null)
			{
				tour.MaxNumberOfTourists += reservation.Participants.Count;
				tourRepo.Update(tour);
			}

			// Sačuvaj izmene rezervacije u CSV
			_serializer.ToCSV(FilePath, _reservations);
		}
    
}