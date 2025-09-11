using System;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;
using BookingApp.Services;

namespace BookingApp.Presentation.View
{
    public partial class WhereverWheneverPage : Page
    {
        public WhereverWheneverPage(User guest, ReservationService reservationService, AccommodationService accommodationService,
            int guests, int nights, DateTime? from, DateTime? to)
        {
            InitializeComponent();

            var vm = new WhereverWheneverViewModel(guest, reservationService, accommodationService, guests, nights, from, to);
            vm.NavigateAction = page => this.NavigationService.Navigate(page);
            DataContext = vm;
        }
    }
}