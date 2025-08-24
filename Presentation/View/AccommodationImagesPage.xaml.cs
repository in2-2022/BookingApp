using System.Windows.Controls;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View
{
    public partial class AccommodationImagesPage : Page
    {
        public AccommodationImagesPage()
        {
            InitializeComponent();
            if (DataContext is AccommodationImagesPageViewModel vm)
            {
                vm.OnRequestNavigation += PageRequested;
            }
        }

        private void PageRequested(Page page)
        {
            // Ako je page null -> Back navigacija
            if (page == null)
            {
                if (NavigationService.CanGoBack)
                    NavigationService.GoBack();
            }
            else
            {
                NavigationService.Navigate(page);
            }
        }
    }
}