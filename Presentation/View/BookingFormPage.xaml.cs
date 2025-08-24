using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;
using BookingApp.Services;
using System;
using System.Collections.Generic;

namespace BookingApp.Presentation.View
{
    public partial class BookingFormPage : Page
    {
        public BookingFormPage(Accommodation accommodation, User guest, ReservationService reservationService,
            int numberOfNights, DateTime from, DateTime to)
        {
            InitializeComponent();

            var vm = new BookingFormViewModel(accommodation, guest, reservationService, numberOfNights, from, to);
            vm.NavigateAction = page => this.NavigationService.Navigate(page);
            this.DataContext = vm;
            //DataContext = new BookingFormViewModel(accommodation, guest, reservationService, numberOfNights, from, to);
        }
    }
}