using System.Windows.Controls;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View
{
    public partial class TourStatisticsPage : Page
    {
        private readonly TourStatisticsPageViewModel _viewModel;

        public TourStatisticsPage()
        {
            InitializeComponent();

            _viewModel = new TourStatisticsPageViewModel();

            // Povezivanje dugmeta nazad
            _viewModel.BackAction = () =>
            {
                if (this.NavigationService?.CanGoBack == true)
                    this.NavigationService.GoBack();
            };

            DataContext = _viewModel;
        }
    }
}