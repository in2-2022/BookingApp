using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Model;
using BookingApp.Repository;

namespace BookingApp.Services;

public class TourService 
{
     private readonly TourRepository _tourRepo;
        private readonly TourReservationRepository _reservationRepo;
    
        private readonly ITourRepository _tourRepository;

        public TourService()
        {
            _tourRepo = new TourRepository();
            _tourRepository = Injector.CreateInstance<ITourRepository>();
            _reservationRepo = new TourReservationRepository();
        }

        public List<Tour> GetAll()
        {
            return _tourRepository.GetAll();
        }
        // Dohvati sve ture
        public List<Tour> GetAllTours()
        {
            return _tourRepo.GetAll();
        }
        public Tour GetByName(string name)
        {
            return _tourRepository.GetByName(name);
        }        
        
        public Tour GetById(int tourId)
        {
            return GetAllTours().FirstOrDefault(t => t.Id == tourId);
        }

        // Pretraga tura po parametrima
        public List<Tour> SearchTours(string? city = null,
                                      string? country = null,
                                      double? maxDurationInHours = null,
                                      Language? language = null,
                                      int? requestedGroupSize = null)
        {
            return _tourRepo.SearchTours(city, country, maxDurationInHours, language, requestedGroupSize);
        }

        // Dohvati sve lokacije
        public List<Location> GetAllLocations()
        {
            return _tourRepo.GetLocations();
        }

        // Dohvati sve jezike
        public List<Language> GetAllLanguages()
        {
            return _tourRepo.GetLanguages();
        }
        
        public List<Location> GetLocations()
        {
            return _tourRepository.GetLocations();
        }

        public List<Language> GetLanguages()
        {
            return _tourRepository.GetLanguages();
        }

        public void AddTour(Tour tour)
        {
            _tourRepository.AddTour(tour);
        }
        
        // Dohvati alternativne ture na istoj lokaciji (osim odabrane)
        public List<Tour> GetAlternativeTours(Location location, string tourName)
        {
            return _tourRepo.GetAlternativeTours(location, tourName);
        }

        // Dohvati ture po lokaciji
        public List<Tour> GetToursByLocation(Location location)
        {
            return _tourRepo.GetToursByLocation(location);
        }

        // Kreiranje rezervacije
        public void CreateReservation(TourReservation reservation)
        {
            if (reservation == null) throw new ArgumentNullException(nameof(reservation));

            // Smanji broj slobodnih mesta
            var tour = _tourRepo.GetById(reservation.TourRealizationId);
            if (tour == null) throw new Exception("Tura ne postoji.");

            if (tour.MaxNumberOfTourists < reservation.Participants.Count)
                throw new Exception($"Nema dovoljno slobodnih mesta. Preostalo: {tour.MaxNumberOfTourists}");

            tour.MaxNumberOfTourists -= reservation.Participants.Count;
            _tourRepo.Update(tour);

            // Sačuvaj rezervaciju
            _reservationRepo.Save(reservation);
        }

        // Dohvati rezervacije za turu
        public List<TourReservation> GetReservationsByTourId(int tourId)
        {
            return _reservationRepo.GetAll()
                .Where(r => r.TourRealizationId == tourId)
                .ToList();
        }

        // Otkazivanje rezervacije
        public void CancelReservation(int reservationId)
        {
            _reservationRepo.CancelReservation(reservationId);
        }
        
        // Dohvati završene ture za turistu
        public List<Tour> GetCompletedToursForTourist(int touristId)
        {
            // sve rezervacije tog turiste
            var touristReservations = _reservationRepo.GetAll()
                .Where(r => r.TouristId == touristId)
                .ToList();

            var completedTours = new List<Tour>();

            foreach (var reservation in touristReservations)
            {
                // Pretpostavljam da TourRealizationId zapravo pokazuje na Tour.Id ili neku realizaciju ture
                var tour = _tourRepo.GetById(reservation.TourRealizationId);

                if (tour != null && tour.IsCompleted) 
                {
                    completedTours.Add(tour);
                }
            }

            return completedTours;
        }

}