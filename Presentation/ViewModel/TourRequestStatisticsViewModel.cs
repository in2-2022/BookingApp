using BookingApp.Model;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveCharts;
using LiveCharts.Wpf;
using System.Collections.ObjectModel;

namespace BookingApp.ViewModels
{
    public class TourRequestsStatisticsVM : ViewModelBase
    {
        private readonly TourRequestCsvService _csvRequestService;
        private readonly RequestStatisticsService _regularRequestService;
        private readonly bool _useCsvData;

        public User LoggedInUser { get; set; }

        private ObservableCollection<string> _years;
        private bool _alltime;
        private string _selectedYear;
        private float _averageNumberOfPeopleInAccepted;
        private float _percentageOfAccepted;
        private float _percentageOfOthers;

        // New properties for filtering
        private string _selectedLocation;
        private Language _selectedLanguage;

        public bool Alltime
        {
            get => _alltime;
            set
            {
                if(SetProperty(ref _alltime, value))
                {
                    GetValues();
                    OnPropertyChanged(nameof(AverageNumberOfPeopleInAccepted));
                    OnPropertyChanged(nameof(PercentageOfAccepted));
                    OnPropertyChanged(nameof(PercentageOfOthers));
                    OnPropertyChanged(nameof(Years));
                }
            } 
        }

        public ObservableCollection<string> Years
        {
            get => _years;
            set => SetProperty(ref _years, value);
        }

        public string SelectedYear
        {
            get => _selectedYear;
            set
            {
                if (SetProperty(ref _selectedYear, value))
                {
                    GetValues();
                    OnPropertyChanged(nameof(AverageNumberOfPeopleInAccepted));
                    OnPropertyChanged(nameof(PercentageOfAccepted));
                    OnPropertyChanged(nameof(PercentageOfOthers));
                }
            }
        }

        public string SelectedLocation
        {
            get => _selectedLocation;
            set => SetProperty(ref _selectedLocation, value);
        }

        public Language SelectedLanguage
        {
            get => _selectedLanguage;
            set => SetProperty(ref _selectedLanguage, value);
        }

        private void ToggleButton_Checked(object sender, System.Windows.RoutedEventArgs e)
        {
           Alltime = true;
        }

        private void ToggleButton_Unchecked(object sender, System.Windows.RoutedEventArgs e)
        {
            Alltime = false;
        }

        public float AverageNumberOfPeopleInAccepted
        {
            get => _averageNumberOfPeopleInAccepted;
            set => SetProperty(ref _averageNumberOfPeopleInAccepted, value);
        }

        public float PercentageOfAccepted
        {
            get => _percentageOfAccepted;
            set => SetProperty(ref _percentageOfAccepted, value);
        }

        public float PercentageOfOthers
        {
            get => _percentageOfOthers;
            set => SetProperty(ref _percentageOfOthers, value);
        }

        // Constructor with option to use CSV data
        public TourRequestsStatisticsVM(User loggedInUser, bool useCsvData = false, string csvFilePath = null)
        {
            LoggedInUser = loggedInUser;
            _useCsvData = useCsvData;

            if (_useCsvData)
            {
                // Use CSV service
                if (!string.IsNullOrEmpty(csvFilePath))
                {
                    _csvRequestService = new TourRequestCsvService(loggedInUser.Id, csvFilePath);
                }
                else
                {
                    _csvRequestService = new TourRequestCsvService(loggedInUser.Id); // Uses sample data
                }
                
                LanguageRequestCounts = _csvRequestService.GetLanguageCounts();
                LocationRequestCounts = _csvRequestService.GetLocationCounts();
                Years = new ObservableCollection<string>(_csvRequestService.GetYears().Distinct());
            }
            else
            {
                // Use regular service
                _regularRequestService = new RequestStatisticsService(loggedInUser.Id);
                LanguageRequestCounts = _regularRequestService.GetLanguageCounts();
                LocationRequestCounts = _regularRequestService.GetLocationCounts();
                Years = new ObservableCollection<string>(_regularRequestService.GetYears().Distinct());
            }
            
            if (Years.Count > 0)
                SelectedYear = Years[0];
            
            Alltime = true;
            GetValues();

            SetupLanguageAxes();
            SetupLocationAxes();
        }

        public void GetValues()
        {
            if (_useCsvData)
            {
                GetValuesFromCsv();
            }
            else
            {
                GetValuesFromRegularService();
            }
        }

        private void GetValuesFromCsv()
        {
            if (Alltime)
            {
                AverageNumberOfPeopleInAccepted = _csvRequestService.GetAveragePeopleCountOnAccepted();
                PercentageOfAccepted = (float)Math.Round(_csvRequestService.GetAcceptedPercentage() * 100, 2);
                PercentageOfOthers = (float)Math.Round(_csvRequestService.GetRestPercentage() * 100, 2);
                return;
            }

            AverageNumberOfPeopleInAccepted = _csvRequestService.GetAveragePeopleCountOnAccepted(SelectedYear);
            PercentageOfAccepted = (float)Math.Round(_csvRequestService.GetAcceptedPercentage(SelectedYear) * 100, 2);
            PercentageOfOthers = (float)Math.Round(_csvRequestService.GetRestPercentage(SelectedYear) * 100, 2);
        }

        private void GetValuesFromRegularService()
        {
            if (Alltime)
            {
                AverageNumberOfPeopleInAccepted = _regularRequestService.GetAveragePeopleCountOnAccepted();
                PercentageOfAccepted = (float)Math.Round(_regularRequestService.GetAcceptedPercentage() * 100, 2);
                PercentageOfOthers = (float)Math.Round(_regularRequestService.GetRestPercentage() * 100, 2);
                return;
            }

            AverageNumberOfPeopleInAccepted = _regularRequestService.GetAveragePeopleCountOnAccepted(SelectedYear);
            PercentageOfAccepted = (float)Math.Round(_regularRequestService.GetAcceptedPercentage(SelectedYear) * 100, 2);
            PercentageOfOthers = (float)Math.Round(_regularRequestService.GetRestPercentage(SelectedYear) * 100, 2);
        }

        public void SetupLanguageAxes()
        {
            SeriesCollectionLanguages = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Requests",
                    Values = new ChartValues<int>(LanguageRequestCounts.Values)
                }
            };

            LanguageLabels = LanguageRequestCounts.Keys.Select(k => k.ToString()).ToArray();
        }

        public void SetupLocationAxes()
        {
            SeriesCollectionLocations = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Requests",
                    Values = new ChartValues<int>(LocationRequestCounts.Values)
                }
            };

            LocationLabels = LocationRequestCounts.Keys.Select(k => k.ToString()).ToArray();
        }

        // METHODS FOR FILTERED STATISTICS - Updated to use appropriate service
        public Dictionary<string, int> GetYearlyRequestCountsByLocation(string location)
        {
            return _useCsvData 
                ? _csvRequestService.GetYearlyRequestCountsByLocation(location)
                : _regularRequestService.GetYearlyRequestCountsByLocation(location);
        }

        public Dictionary<string, int> GetMonthlyRequestCountsByLocation(string location, string year)
        {
            return _useCsvData 
                ? _csvRequestService.GetMonthlyRequestCountsByLocation(location, year)
                : _regularRequestService.GetMonthlyRequestCountsByLocation(location, year);
        }

        public Dictionary<string, int> GetYearlyRequestCountsByLanguage(Language language)
        {
            return _useCsvData 
                ? _csvRequestService.GetYearlyRequestCountsByLanguage(language)
                : _regularRequestService.GetYearlyRequestCountsByLanguage(language);
        }

        public Dictionary<string, int> GetMonthlyRequestCountsByLanguage(Language language, string year)
        {
            return _useCsvData 
                ? _csvRequestService.GetMonthlyRequestCountsByLanguage(language, year)
                : _regularRequestService.GetMonthlyRequestCountsByLanguage(language, year);
        }

        public int GetRequestCountByLocation(string location)
        {
            return _useCsvData 
                ? _csvRequestService.GetRequestCountByLocation(location)
                : _regularRequestService.GetRequestCountByLocation(location);
        }

        public int GetRequestCountByLanguage(Language language)
        {
            return _useCsvData 
                ? _csvRequestService.GetRequestCountByLanguage(language)
                : _regularRequestService.GetRequestCountByLanguage(language);
        }

        public Dictionary<Language, int> LanguageRequestCounts { get; private set; }
        public SeriesCollection SeriesCollectionLanguages { get; private set; }
        public string[] LanguageLabels { get; private set; }

        public Dictionary<string, int> LocationRequestCounts { get; private set; }
        public SeriesCollection SeriesCollectionLocations { get; private set; }
        public string[] LocationLabels { get; private set; }
    }
}