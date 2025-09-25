using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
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
       private string? _guests;
       public string? Guests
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

           if (!int.TryParse(Guests, out int guests))
           {
               AddError(nameof(Guests), "Please enter a number.");
           }
           else if (guests < 1)
           {
               AddError(nameof(Guests), "Number of guests cannot be less than 1.");
           }
           else if (guests > 25)
           {
               AddError(nameof(Guests), $"Number of guests cannot be greater than 25.");
           }
       }
       private string? _days;
       public string? Days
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

           if (!int.TryParse(Days, out int days))
           {
               AddError(nameof(Days), "Please enter a number.");
           }
           else if (days < 1)
           {
               AddError(nameof(Days), "Number of guests cannot be less than 1.");
           }
           else if (days > 60)
           {
               AddError(nameof(Days), $"Number of guests cannot be greater than 60.");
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
           
           IncreaseGuestsCommand = new RelayCommand(_ =>
           {
               if (!int.TryParse(Guests, out int guests))
                   guests = 1; 

               if (guests < 25) // maksimalno
                   guests++;
               Guests = guests.ToString();
           });

           DecreaseGuestsCommand = new RelayCommand(_ =>
           {
               if (!int.TryParse(Guests, out int guests))
                   guests = 1;
               if (guests > 1) // minimalno
                   guests--;
               Guests = guests.ToString();
           });

           IncreaseDaysCommand = new RelayCommand(_ =>
           {
               if (!int.TryParse(Days, out int days))
                   days = 1; 

               if (days < 60) // maksimalno
                   days++;
               Days = days.ToString();
           });
           DecreaseDaysCommand = new RelayCommand(_ =>
           {
               if (!int.TryParse(Days, out int days))
                   days = 1;
               if (days > 1) // minimalno
                   days--;
               Days = days.ToString();
           });
        }
        
        private void ShowAllImages(object parameter)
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

        private void Search()
        {
            if (HasErrors)
            {
                System.Windows.MessageBox.Show("Please fix the validation errors before continuing (they are highlighted in red).", 
                    "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            int? guests = null;
            if (!string.IsNullOrWhiteSpace(Guests))
            {
                if (int.TryParse(Guests, out int g))
                    guests = g;
            }

            int? days = null;
            if (!string.IsNullOrWhiteSpace(Days))
            {
                if (int.TryParse(Days, out int d))
                    days = d;
            }
            var results = _accommodationService.SearchAccommodation(Name, Country, City, Type, guests,days)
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
            }
        }
        
        private bool _isDemoActive = false;
        private System.Windows.Threading.DispatcherTimer _demoTimer;
        private int _demoStep = 0;

    // Referenca na kontrole koje želimo da manipulišemo
        public TextBox CountryTextBox { get; set; }
        public TextBox CityTextBox { get; set; }
        public ComboBox TypeComboBox { get; set; }
        public bool ShowStopDemoButton => IsDemoRunning;
        private bool _isDemoRunning = false;
        public bool IsDemoRunning
        {
            get => _isDemoRunning;
            set 
            { 
                if (SetProperty(ref _isDemoRunning, value))
                {
                    OnPropertyChanged(nameof(ShowStopDemoButton));
                }
            }
        }
        private string _demoMessage;
        public string DemoMessage
        {
            get => _demoMessage;
            set => SetProperty(ref _demoMessage, value);
        }

        private string _originalCity;
        private string _originalCountry;
        private Accommodation.AccommodationType? _originalType;
        private string _originalName;
        private string _originalDays;
        private string _originalGuests;
        private ObservableCollection<AccommodationDto> _originalResults;
        public ICommand StopDemoCommand => new RelayCommand(_ => StopDemo());
        
        private bool _isButtonHighlighted;
        public bool IsButtonHighlighted
        {
            get => _isButtonHighlighted;
            set => SetProperty(ref _isButtonHighlighted, value);
        }

        
        public void StartDemo()
        {
            if (_isDemoActive) return;
            _originalCity = City;
            _originalCountry = Country;
            _originalType = Type;
            _originalName = Name;
            _originalDays = Days;
            _originalGuests = Guests;
            _originalResults = Results;
            _isDemoActive = true;
            _demoStep = 0;
            IsDemoRunning = true;
            DemoMessage = "Demo started. Press 'Stop Demo' to exit demo mode.";

            _demoTimer = new System.Windows.Threading.DispatcherTimer();
            _demoTimer.Interval = TimeSpan.FromSeconds(5);
            _demoTimer.Tick += DemoTick;
            _demoTimer.Start();
        }

        public void StopDemo()
        {
            if (!_isDemoActive) return;
            _isDemoActive = false;
            _demoTimer?.Stop();
            _demoTimer.Tick -= DemoTick;
            City=_originalCity;
            Country=_originalCountry;
            Type=_originalType;
            Name=_originalName;
            Days=_originalDays;
            Guests=_originalGuests;
            Results = _originalResults;
            IsDemoRunning = false;
            DemoMessage = string.Empty;
        }

        private async void DemoTick(object sender, EventArgs e)
        {
            if (!_isDemoActive) return;

            switch (_demoStep)
            {
                case 0:
                    ClearInputs();
                    ViewAll();
                    await Task.Delay(1000);
                    DemoMessage = "You can search accommodations based on any prameters\n" +
                                  "Example: entering country, city and selecting a type of accommodation.";
                    await SimulateTextTyping(CountryTextBox, "Spain", 150);
                    break;
                case 1:
                    await SimulateTextTyping(CityTextBox, "Madrid", 150);
                    break;
                case 2:
                    await SimulateComboBoxSelection(TypeComboBox, "House", 350);
                    break;
                case 3:
                    DemoMessage = "Clicking the search button";
                    // Highlight dugme
                    IsButtonHighlighted = true;
                    await Task.Delay(1800);

                    // Pokreni search
                    SearchCommand.Execute(null);

                    await Task.Delay(1800);
                     IsButtonHighlighted= false;
                    break;
            }
            // Ciklican demo
            _demoStep++;
            if (_demoStep > 3) _demoStep = 0;
        }

        
        private async Task SimulateTextTyping(TextBox textBox, string text, int delay)
        {
            textBox.Text = string.Empty;
            foreach (char c in text)
            {
                textBox.Text += c;
                await Task.Delay(delay);
            }
        }

        private async Task SimulateComboBoxSelection(ComboBox comboBox, string selectedItemContent, int delay)
        {
            comboBox.IsDropDownOpen = true;
            await Task.Delay(delay);

            var item = comboBox.Items.OfType<object>().FirstOrDefault(i => i.ToString() == selectedItemContent);
            if (item != null)
            {
                comboBox.SelectedItem = item;
                await Task.Delay(delay);
            }

            comboBox.IsDropDownOpen = false;
        }



    }
    
