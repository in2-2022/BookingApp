using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Presentation.View;
using BookingApp.Services;
using BookingApp.Services.Dtos;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel;

public class SearchAccommodationViewModel: ViewModelBase
{
    private readonly AccommodationService _accommodationService = new AccommodationService();
        private readonly ReservationService _reservationService = new ReservationService();
        private readonly User _loggedInUser;
    
        public Accommodation.AccommodationType? Type { get; set; }
        
        public Array AccommodationTypes { get; } = Enum.GetValues(typeof(Accommodation.AccommodationType));
       private int? _guests;
       public int? Guests
       {
           get => _guests;
           set
           {
               if (SetProperty(ref _guests, value))
               {
                   ValidateGuests();
               }
           }
       }

       private void ValidateGuests()
       {
           ClearErrors(nameof(Guests));

           if (Guests == null) return; // prazno polje je dozvoljeno

           if (Guests < 1 || Guests > 25 || !(Guests % 1 == 0))
           {
               AddError(nameof(Guests), "Guests must be between 1 and 25.");
           }
       }
       private int? _days;
       public int? Days
       {
           get => _days;
           set
           {
               if (SetProperty(ref _days, value))
               {
                   ValidateDays();
               }
           }
       }

       private void ValidateDays()
       {
           ClearErrors(nameof(Days));

           if (Days == null) return; // prazno polje je dozvoljeno

           if (Days < 1 || Days > 60 || !(Days % 1 == 0))
           {
               AddError(nameof(Days), "Days must be between 1 and 60.");
           }
       }
       private string? _name;
       public string? Name
       {
           get => _name;
           set
           {
               if (SetProperty(ref _name, value))
               {
                   ValidateName();
               }
           }
       }
       private string? _country;
       public string? Country
       {
           get => _country;
           set
           {
               if (SetProperty(ref _country, value))
               {
                   ValidateCountry();
               }
           }
       }
       private string? _city;
       public string? City
       {
           get => _city;
           set
           {
               if (SetProperty(ref _city, value))
               {
                   ValidateCity();
               }
           }
       }

       private void ValidateName()
       {
           ClearErrors(nameof(Name));

           if (string.IsNullOrWhiteSpace(Name)) return; // prazno polje je dozvoljeno

           if (!Name.All(char.IsLetter))
           {
               AddError(nameof(Name), "Name can only contain letters.");
           }
       }
       
       private void ValidateCountry()
       {
           ClearErrors(nameof(Country));

           if (string.IsNullOrWhiteSpace(Country)) return; // prazno polje je dozvoljeno

           if (!Country.All(char.IsLetter))
           {
               AddError(nameof(Country), "Country can only contain letters.");
           }
       }
       private void ValidateCity()
       {
           ClearErrors(nameof(City));

           if (string.IsNullOrWhiteSpace(City)) return; // prazno polje je dozvoljeno

           if (!City.All(char.IsLetter))
           {
               AddError(nameof(City), "City can only contain letters.");
           }
       }
       

        private ObservableCollection<AccommodationDto> _results;

        public ObservableCollection<AccommodationDto> Results
        {
            get => _results;
            set
            {
                _results = value;
                OnPropertyChanged(nameof(Results));
            }
        }

        public ICommand SearchCommand { get; }
        public ICommand ViewAllCommand { get; }
        public ICommand BookCommand { get; }
        public ICommand ShowAllImagesCommand { get; }
        
        public ICommand IncreaseGuestsCommand { get; }
        public ICommand DecreaseGuestsCommand { get; }
        public ICommand IncreaseDaysCommand { get; }
        public ICommand DecreaseDaysCommand { get; }
    

        public SearchAccommodationViewModel(User loggedInUser)
        {
            _loggedInUser = loggedInUser;
            
            Results = new ObservableCollection<AccommodationDto>(_accommodationService.GetAll()
                .Select(a=>new AccommodationDto
            {
                Id = a.Id,
                Name = a.Name,
                Country = a.Country,
                City = a.City,
                Type = a.Type.ToString(),
                MaxGuestsNumber = a.MaxGuestsNumber,
                ImagePaths = a.ImagePaths
                
            }));
            SearchCommand = new RelayCommand(_ => Search());
            ViewAllCommand = new RelayCommand(_ => ViewAll());
            BookCommand = new RelayCommand(Book, CanBook);
            ShowAllImagesCommand = new RelayCommand(ShowAllImages);
            
            // Komande za + i -
            IncreaseGuestsCommand = new RelayCommand(_ => Guests = (Guests ?? 0) + 1);
            DecreaseGuestsCommand = new RelayCommand(_ => { if ((Guests ?? 0) > 1) Guests--; });

            IncreaseDaysCommand = new RelayCommand(_ => Days = (Days ?? 0) + 1);
            DecreaseDaysCommand = new RelayCommand(_ => { if ((Days ?? 0) > 1) Days--; });
        }
        

     private bool IsValidName(string name)
     {
         return name.All(char.IsLetter);
     }
     private bool IsStrictlyNumber(int number)
     {
         return number > 0 && number % 1 == 0;
     }
        
        private void ShowAllImages(object parameter)
        {
            if (parameter is AccommodationDto acc)
            {
                var page = new AccommodationImagesPage
                {
                    DataContext = new AccommodationImagesPageViewModel(acc.Id)
                };

                if (page.DataContext is AccommodationImagesPageViewModel vm)
                {
                    vm.OnRequestNavigation += p =>
                    {
                        // Back navigacija: vrati na SearchAccommodationPage 
                        GuestOverview.MainFrameInstance.GoBack();
                    };
                }

                GuestOverview.MainFrameInstance.Navigate(page);
            }
        }

        private void Search()
        {
            if (HasErrors)
            {
                System.Windows.MessageBox.Show("Please fix the validation errors before continuing (they are highlighted in red).", 
                    "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var results = _accommodationService.SearchAccommodation(Name, Country, City, Type, Guests, Days)
                .Select(a=>new AccommodationDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Country = a.Country,
                    City = a.City,
                    Type = a.Type.ToString(),
                    MaxGuestsNumber = a.MaxGuestsNumber,
                    ImagePaths = a.ImagePaths
                });

            Results = new ObservableCollection<AccommodationDto>(results);

            if (!Results.Any())
            {
                System.Windows.MessageBox.Show("No accommodations found matching your criteria.", "Search Results");
            }
            
            ClearInputs();
            
        }

        private void ViewAll()
        {
            Results = new ObservableCollection<AccommodationDto>(_accommodationService.GetAll()
                .Select(a=>new AccommodationDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Country = a.Country,
                    City = a.City,
                    Type = a.Type.ToString(),
                    MaxGuestsNumber = a.MaxGuestsNumber,
                    ImagePaths = a.ImagePaths
                
                }));
            ClearInputs();
        }
        
        private void ClearInputs()
        {
            Name = string.Empty;
            Country = string.Empty;
            City = string.Empty;
            Type = null;
            Guests = null;
            Days = null;
            OnPropertyChanged(nameof(Name));
            OnPropertyChanged(nameof(Country));
            OnPropertyChanged(nameof(City));
            OnPropertyChanged(nameof(Type));
            OnPropertyChanged(nameof(Guests));
            OnPropertyChanged(nameof(Days));
        }


        private bool CanBook(object parameter) => parameter is AccommodationDto;

        private void Book(object parameter)
        {
            if (parameter is AccommodationDto acc)
            {
                var bookingPage = new BookingPage(acc.Id, _loggedInUser, _reservationService);
                GuestOverview.MainFrameInstance.Navigate(bookingPage);
                if (bookingPage.DataContext is BookingPageViewModel vm)
                {
                    vm.OnRequestNavigation += p =>
                    {
                        // Back navigacija: vrati na SearchAccommodationPage 
                        GuestOverview.MainFrameInstance.GoBack();
                    };
                }
            }
        }
    }
    
