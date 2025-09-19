using System.Windows;
using System.Windows.Controls;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View
{public partial class TouristOverview : Page
    {
        private readonly TouristOverviewViewModel _viewModel;
        
       

        public TouristOverview()
        {
            InitializeComponent();

            _viewModel = new TouristOverviewViewModel();

            // Povezivanje navigacije na AllToursPage
            _viewModel.NavigateToAllToursAction = () =>
            {
                // Navigacija unutar Frame-a
                var allToursPage = new AllToursPage();
                this.NavigationService?.Navigate(allToursPage);
                
            };
            
            // --- Navigacija na SearchedToursPage ---
            _viewModel.NavigateToSearchedToursAction = (parameters) =>
            {
                var searchedPage = new SearchedToursPage(
                    parameters.Country,
                    parameters.City,
                    parameters.Language,
                    parameters.NumberOfPeople,
                    parameters.Duration
                );
                this.NavigationService?.Navigate(searchedPage);
            };
            
            // --- NAVIGACIJA NA MYREQUESTSPAGE ---
            _viewModel.NavigateRequestsCommand = new RelayCommand(_ =>
            {
                var mainWindow = Application.Current.MainWindow as MainWindow;
                var currentUser = mainWindow?.CurrentUser;

                if (currentUser != null)
                {
                    this.NavigationService?.Navigate(new MyRequestsPage());
                }

                var requestsPage = new MyRequestsPage(); // prosledimo turistId
                this.NavigationService?.Navigate(requestsPage);
            });


            DataContext = _viewModel;
        }
    }
}