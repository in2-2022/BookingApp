using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Services;

namespace BookingApp.Presentation.View
{
    public partial class OwnerHomePage : Page
    {
        private readonly User _user;

        public OwnerHomePage(User user)
        {
            InitializeComponent();
            _user = user;

            this.Loaded += OwnerHomePage_Loaded;
        }

        private void OwnerHomePage_Loaded(object sender, RoutedEventArgs e)
        {
            var reservationService = new ReservationService();
            var guestRatingService = new GuestRatingService();
            var accommodationService = new AccommodationService();

            // Uzmi sve rezervacije vlasnika
            var reservations = reservationService.GetAll()
                .Where(r => accommodationService.GetOwnerByAccommodationId(r.AccommodationId) == _user.Id) // pretpostavljam da postoji ovo polje
                .ToList();

            // Proveri ima li neocenjenih gostiju unutar 5 dana od check-out
            var unrated = reservations
                .Where(r => r.CheckOutDate <= DateTime.Now 
                            && (DateTime.Now - r.CheckOutDate).TotalDays <= 5
                            && r.GuestRatingId == 0)
                .ToList();

            if (unrated.Any())
            {
                var result = MessageBox.Show(
                    $"You have {unrated.Count} guests that are not yet rated. Do you want to rate them now?",
                    "Notification",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Information
                );

                if (result == MessageBoxResult.Yes)
                {
                    // Pronađi roditeljski OwnerOverview prozor
                    if (Window.GetWindow(this) is OwnerOverview ownerWindow)
                    {
                        // Navigiraj na MyReservationsPage
                        ownerWindow.MainContent.Navigate(new MyReservationsPage(_user));
                    }
                }
            }
        }
    }
}
