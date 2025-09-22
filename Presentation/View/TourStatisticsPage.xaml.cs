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

            // Inicijalizacija ViewModel-a
            _viewModel = new TourStatisticsPageViewModel();
            DataContext = _viewModel;
        }
    }
}