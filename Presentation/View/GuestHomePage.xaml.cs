using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;
using BookingApp.Services;

namespace BookingApp.Presentation.View
{
    public partial class GuestHomePage : Page
    {
        public GuestHomePage(User guest)
        {
            InitializeComponent();

            var vm = new GuestHomeViewModel(guest, new ReservationService(), new AccommodationService());
            vm.NavigateAction = page => this.NavigationService.Navigate(page);
            DataContext = vm;
        }
    }
}
