using System.Windows.Controls;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View
{
    public partial class TourNotificationPage : Page
    {
        private readonly TourNotificationViewModel _viewModel;

        public TourNotificationPage()
        {
            InitializeComponent();

            _viewModel = new TourNotificationViewModel();

            // Delegat za back navigaciju
            _viewModel.NavigateBackAction = () =>
            {
                if (this.NavigationService?.CanGoBack == true)
                    this.NavigationService.GoBack();
            };

            DataContext = _viewModel;
        }
    }
}