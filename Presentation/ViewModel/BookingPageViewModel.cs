using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Presentation.View;
using BookingApp.ViewModels;
using System.Windows.Media;

namespace BookingApp.Presentation.ViewModel
{
    public class BookingPageViewModel : ViewModelBase
    {
        private readonly Accommodation _accommodation;
        private readonly User _guest;
        private readonly ReservationService _reservationService;

        public BookingPageViewModel(Accommodation accommodation, User guest, ReservationService reservationService)
        {
            _accommodation = accommodation;
            _guest = guest;
            _reservationService = reservationService;
            NumberOfNights = _accommodation.MinReservationDays.ToString();
            FindDatesCommand = new RelayCommand(_ => FindDates());
            IncreaseNightsCommand = new RelayCommand(_ =>
            {
                if (!int.TryParse(NumberOfNights, out int nights))
                    nights = 1; 
                if (nights < 60) // maksimalno
                    nights++;
                NumberOfNights = nights.ToString();
            });
            DecreaseNightsCommand = new RelayCommand(_ =>
            {
                if (!int.TryParse(NumberOfNights, out int nights))
                    nights = 1;
                if (CanDecreaseNights) 
                    nights--;
                NumberOfNights = nights.ToString();
            });
        }
        
        private string _numberOfNights;
        public string NumberOfNights
        {
            get => _numberOfNights;
            set { 
                if (SetProperty(ref _numberOfNights, value))
                {
                     ValidateNights();
                    ValidateDateRange();
                    OnPropertyChanged(nameof(CanDecreaseNights));
                }
            }
        }

        private DateTime? _fromDate;
        public DateTime? FromDate
        {
            get => _fromDate;
            set
            {
                if (SetProperty(ref _fromDate, value))
                {
                    ValidateDateRange();
                }
            }
        }

        private DateTime? _toDate;
        public DateTime? ToDate
        {
            get => _toDate;
            set { if (SetProperty(ref _toDate, value))
            {
                ValidateDateRange();
            } }
        }

        public ICommand FindDatesCommand { get; }
        
        public ICommand IncreaseNightsCommand { get; }
        public ICommand DecreaseNightsCommand { get; }
        public bool CanDecreaseNights => (int.Parse(NumberOfNights) > _accommodation.MinReservationDays);

        public string MinDaysMessage => $"Minimum stay for this accommodation is {_accommodation.MinReservationDays} nights.";
        private bool IsStrictlyNumber(int number)
        {
            return number > 0 && number % 1 == 0;
        }
        private void ValidateNights()
        {
            ClearErrors(nameof(NumberOfNights));

            if (!int.TryParse(NumberOfNights, out int nights))
            {
                AddError(nameof(NumberOfNights), "Please enter a number.");
                return;
            }

            if (nights < _accommodation.MinReservationDays || nights > 60)
                AddError(nameof(NumberOfNights), $"Number of nights must be between {_accommodation.MinReservationDays} and 60.");
        }

        private void ValidateDateRange()
        {
            ClearErrors(nameof(FromDate));
            ClearErrors(nameof(ToDate));

            // Validacija FromDate
            if (FromDate.HasValue && FromDate < DateTime.Today)
                AddError(nameof(FromDate), "Start date cannot be in the past.");

            // Validacija ToDate
            if (ToDate.HasValue && ToDate < DateTime.Today)
                AddError(nameof(ToDate), "End date cannot be in the past.");

            if (FromDate.HasValue && ToDate.HasValue)
            {
                if (ToDate < FromDate)
                    AddError(nameof(ToDate), "End date cannot be before start date.");

                if (int.TryParse(NumberOfNights, out int nights))
                {
                    if ((ToDate - FromDate).Value.TotalDays < nights)
                        AddError(nameof(ToDate), $"Period must be at least {nights} days.");
                }
            }
        }

        private void FindDates()
        {
            if (HasErrors)
            {
                System.Windows.MessageBox.Show("Please fix the validation errors before continuing (they are highlighted in red).", 
                    "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (FromDate == null || ToDate == null)
            {
                MessageBox.Show("Please select both start and end dates.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Otvaramo novi page sa rezultatima
            var bookingStep2Page = new BookingFormPage(_accommodation, _guest, _reservationService, int.Parse(NumberOfNights), FromDate.Value, ToDate.Value);
            GuestOverview.MainFrameInstance.Navigate(bookingStep2Page);
        }
        
        private bool _isDemoRunning = false;
        private System.Windows.Threading.DispatcherTimer _demoTimer;
        private int _demoStep = -1;

        private string _demoMessage;
        public string DemoMessage
        {
            get => _demoMessage;
            set => SetProperty(ref _demoMessage, value);
        }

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

        // Dugme se vidi samo kada je demo aktivan
        public bool ShowStopDemoButton => IsDemoRunning;

        public ICommand StartDemoCommand => new RelayCommand(_ => StartDemo());
        public ICommand StopDemoCommand => new RelayCommand(_ => StopDemo());

        private string _originalNumberOfNights;
        private DateTime? _originalFromDate;
        private DateTime? _originalToDate;
        
        private bool _isDaysHighlighted;
        public bool IsDaysHighlighted
        {
            get => _isDaysHighlighted;
            set { _isDaysHighlighted = value; OnPropertyChanged(nameof(IsDaysHighlighted)); }
        }

        private bool _isFromDateHighlighted;
        public bool IsFromDateHighlighted
        {
            get => _isFromDateHighlighted;
            set { _isFromDateHighlighted = value; OnPropertyChanged(nameof(IsFromDateHighlighted)); }
        }

        private bool _isToDateHighlighted;

        public bool IsToDateHighlighted
        {
            get => _isToDateHighlighted;
            set
            {
                _isToDateHighlighted = value;
                OnPropertyChanged(nameof(IsToDateHighlighted));
            }
        }
        
        private bool _isButtonHighlighted;
        public bool IsButtonHighlighted
        {
            get => _isButtonHighlighted;
            set => SetProperty(ref _isButtonHighlighted, value);
        }


        public void StartDemo()
        {
            if (_isDemoRunning) return;

            // cuvamo originalno stanje
            _originalNumberOfNights = NumberOfNights;
            _originalFromDate = FromDate;
            _originalToDate = ToDate;

            IsDemoRunning = true;
            DemoMessage = "Demo started. Press 'Stop Demo' to exit demo mode.";

            _demoTimer = new System.Windows.Threading.DispatcherTimer();
            _demoTimer.Interval = TimeSpan.FromSeconds(4); 
            _demoStep = -1;

            _demoTimer.Tick += DemoTick;
            _demoTimer.Start();
        }

        private async void DemoTick(object sender, EventArgs e)
        {
           
            switch (_demoStep)
            {
                case -1:
                    IsFromDateHighlighted = false;
                    IsToDateHighlighted = false;
                    Clear();
                    DemoMessage = "Inputs of number of nights and dates are only for example";
                    break;
                case 0:
                    IsDaysHighlighted = true;
                    await Task.Delay(500);
                    HighlightTextBox(_daysTextBox);
                    NumberOfNights = (_accommodation.MinReservationDays + 1).ToString();
                    DemoMessage = $"Changing number of nights to {NumberOfNights}\n" ;
                    break;
                case 1:
                    IsDaysHighlighted = false;
                    UnhighlightTextBox(_daysTextBox);
                    IsFromDateHighlighted = true;
                    DatePickerHelper.OpenCalendar(_fromDatePickerControl);
                    await Task.Delay(1000);
                    FromDate = DateTime.Today.AddDays(2);
                    DemoMessage = $"Selecting start date {FromDate:dd/MM/yyyy}\n";
                    await Task.Delay(1000);
                    _fromDatePickerControl.IsDropDownOpen = false;
                    break;
                case 2:
                    IsFromDateHighlighted = false;
                    IsToDateHighlighted = true;
                    DatePickerHelper.OpenCalendar(_toDatePickerControl);
                    await Task.Delay(1000);
                    ToDate = FromDate?.AddDays(int.Parse(NumberOfNights));
                    DemoMessage = $"Selecting end date {ToDate:dd/MM/yyyy}\n";
                    await Task.Delay(1000);
                    _toDatePickerControl.IsDropDownOpen = false;
                    break;
                case 3:
                    DemoMessage = "When you click on the Find available dates you will be taken to the next page to confirm your reservation";
                    // Highlight dugme
                    IsButtonHighlighted = true;
                    await Task.Delay(2000);
                    IsButtonHighlighted= false;
                    break;
            }

            // Ciklican demo
            _demoStep++;
            if (_demoStep > 3) _demoStep = -1;
            
        }
        public DatePicker _fromDatePickerControl { get; set; }
        public DatePicker _toDatePickerControl { get; set; }
        public TextBox _daysTextBox{ get; set; }
        
        private void Clear()
        {
            NumberOfNights = _accommodation.MinReservationDays.ToString();
            FromDate=null;
            ToDate=null;
        }
        
        private void HighlightTextBox(TextBox textBox) 
        { if (textBox != null) { textBox.BorderBrush = System.Windows.Media.Brushes.Orange; textBox.BorderThickness = new Thickness(2); } }
        private void UnhighlightTextBox(TextBox textBox) 
        { if (textBox != null) 
            { textBox.BorderBrush = System.Windows.Media.Brushes.Gray; textBox.BorderThickness = new Thickness(1); } 
        }

        public void StopDemo()
        {
            if (!_isDemoRunning) return;

            _demoTimer?.Stop();
            _demoTimer.Tick -= DemoTick;

            // Vrati u pocetno stanje
            NumberOfNights = _originalNumberOfNights;
            FromDate = _originalFromDate;
            ToDate = _originalToDate;
            IsFromDateHighlighted = false;
            IsToDateHighlighted = false;
            IsDaysHighlighted = false;
            IsDemoRunning = false;
            DemoMessage = string.Empty;
        }
    }
    
    //simulacija otvaranja kalendara
    public static class DatePickerHelper
    {
        public static void OpenCalendar(DatePicker dp)
        {
            if (dp == null) return;
            dp.ApplyTemplate();

            var button = dp.Template.FindName("PART_Button", dp) as Button;
            button?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }
    }

}
