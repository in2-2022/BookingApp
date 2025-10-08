using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Services.Dtos;
using BookingApp.Model;
using BookingApp.Presentation.View;
using BookingApp.Services;

namespace BookingApp.Presentation.ViewModel
{
    public class WhereverWheneverViewModel : BaseViewModel
    {
        private readonly User _guest;
        private readonly ReservationService _reservationService;
        private readonly AccommodationService _accommodationService;
        private readonly int _guests;
        private readonly int _nights;
        private readonly DateTime? _fromDate;
        private readonly DateTime? _toDate;

        public ObservableCollection<AccommodationDto> Accommodations { get; }

        public Action<Page> NavigateAction { get; set; }

        public WhereverWheneverViewModel(User guest, ReservationService reservationService, AccommodationService accommodationService,
                                         int guests, int nights, DateTime? fromDate, DateTime? toDate)
        {
            _guest = guest;
            _reservationService = reservationService;
            _accommodationService = accommodationService;
            _guests = guests;
            _nights = nights;
            _fromDate = fromDate;
            _toDate = toDate;
            
            var allAccommodations = _accommodationService.GetAll().Select(a=>new AccommodationDto{
                Id = a.Id,
                Name = a.Name,
                Country = a.Country,
                City = a.City,
                Type = a.Type.ToString(),
                MaxGuestsNumber = a.MaxGuestsNumber,
                MinDaysNumber = a.MinReservationDays,
                ImagePaths = a.ImagePaths
            });

            if (_fromDate.HasValue && _toDate.HasValue)
            {
                _fromDate = _fromDate.Value.Date;
                _toDate = _toDate.Value.Date;
            }
            else   //ako nisu uneti datumi, pogledaj za neki period u buducnosti
            {
                _fromDate = DateTime.Now;
                _toDate = DateTime.Now.AddMonths(6);
            }
            
            var resultsList = new ObservableCollection<AccommodationDto>();

            foreach (var accomm in allAccommodations)
            {
                var availableDates =_reservationService.FindAvailableStartDates(accomm.Id, _fromDate.Value, _toDate.Value, nights);
                if (availableDates.Any() && accomm.MaxGuestsNumber>=guests && accomm.MinDaysNumber<=nights)
                {
                    resultsList.Add(accomm);
                }
            }
            
            Accommodations = new ObservableCollection<AccommodationDto>(resultsList);
            

           /* Accommodations = new ObservableCollection<AccommodationDto>(
                _accommodationService.GetAll()
                    .Where(a => a.MaxGuestsNumber >= _guests && a.MinReservationDays <= _nights)
                    .Where(a =>
                    {
                        if (_fromDate.HasValue && _toDate.HasValue)
                        {
                            // Proveri da li postoji barem jedan slobodan datum u opsegu
                            var available = _reservationService.FindAvailableStartDates(a.Id, _fromDate.Value, _toDate.Value, _nights);
                            return available.Any();
                        }
                        else
                        {
                            // Ako nije zadat opseg, traži slobodne datume u nekom vecem opsegu 
                            var searchFrom = DateTime.Now;
                            var searchTo = DateTime.Now.AddMonths(4);
                            var available = _reservationService.FindAvailableStartDates(a.Id, searchFrom, searchTo, _nights);
                            return available.Any();
                        }
                    })
                    .Select(a => new AccommodationDto
                    {
                        Id = a.Id,
                        Name = a.Name,
                        Country = a.Country,
                        City = a.City,
                        Type = a.Type.ToString(),
                        MaxGuestsNumber = a.MaxGuestsNumber,
                        ImagePaths = a.ImagePaths
                    })
            );  */

            ShowImagesCommand = new RelayCommand(ShowImages);
            BookCommand = new RelayCommand(a => Book((AccommodationDto)a));
        }

        public ICommand ShowImagesCommand { get; }
        public ICommand BookCommand { get; }
        //public ICommand BackCommand { get; }
        public event Action<Page> OnRequestNavigation;

        private void ShowImages(object parameter)
        {
            if (parameter is AccommodationDto acc)
            {
                var page = new AccommodationImagesPage
                {
                    DataContext = new AccommodationImagesPageViewModel(acc.Id)
                };
                

                GuestOverview.MainFrameInstance.Navigate(page);
            }
        }

        private void Book(AccommodationDto dto)
        {
            var page = new BookingFormPage(_accommodationService.GetById(dto.Id), _guest, _reservationService,
                                           _nights, _fromDate ?? DateTime.Now, _toDate ?? DateTime.Now.AddMonths(4));
            NavigateAction?.Invoke(page);
        }
    }
}
