using BookingApp.Services;
using System.Windows.Controls;

namespace BookingApp.Presentation.View
{
    public partial class AllAccommodationsPage : Page
    {
        private AccommodationService _accommodationService;

        public AllAccommodationsPage()
        {
            InitializeComponent();
            _accommodationService = new AccommodationService();

            // Samo setujemo ItemsSource, sve ostalo je u XAML DataTemplate-u
            AccommodationsList.ItemsSource = _accommodationService.GetAll();
        }
    }
}