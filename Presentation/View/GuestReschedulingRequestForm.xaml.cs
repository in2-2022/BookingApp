using System;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;
using BookingApp.Repository;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class GuestReschedulingRequestForm : Page
{
        private User LoggedInUser;
        private int ReservationId;
        private DateTime OldStart, OldEnd;
        
        private readonly GuestReschedulingRequestFormViewModel guestReschedulingRequestFormViewModel;

        public GuestReschedulingRequestForm(int reservationId, User guest)
        {
            InitializeComponent();
            LoggedInUser = guest;
            ReservationId = reservationId;
            
            guestReschedulingRequestFormViewModel = new GuestReschedulingRequestFormViewModel(reservationId, guest);

            guestReschedulingRequestFormViewModel.OnRequestSent += NavigateToRequestsPage;

            DataContext = guestReschedulingRequestFormViewModel;
            
           /* var reservation = _reservationService.GetReservationById(reservationId);
            var accommodation = _accommodationService.GetById(reservation.AccommodationId);
            OldStart = reservation.CheckInDate;
            OldEnd = reservation.CheckOutDate;
            
            AccommodationName.Text = $"Accommodation: {accommodation.Name}";
            OldDates.Text = $"{OldStart:yyyy-MM-dd} - {OldEnd:yyyy-MM-dd}";
            NewStart.SelectedDate = OldStart;
            NewEnd.SelectedDate = OldEnd;  */
        }
        
        
        private void NavigateToRequestsPage()
        {
            MessageBox.Show("Your request is sent and is now pending.\nWhen it gets accepted, you will be informed.\nYou can see all of your requests on the \"My Requests\" page Click OK to be redirected there.", 
                "Request sent", MessageBoxButton.OK, MessageBoxImage.Information);

            NavigationService?.Navigate(new GuestRequestsPage(LoggedInUser));
        }

    }   
