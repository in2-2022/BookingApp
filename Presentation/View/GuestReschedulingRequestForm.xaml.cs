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
        private AccommodationService _accommodationService;
        private ReservationService _reservationService;
        private ReschedulingRequestService _reschedulingRequestService;
        
        private readonly GuestReschedulingRequestFormViewModel guestReschedulingRequestFormViewModel;

        public GuestReschedulingRequestForm(int reservationId, User guest, AccommodationService accommodationService, 
            ReservationService reservationService, ReschedulingRequestService reschedulingRequestService)
        {
            InitializeComponent();
            LoggedInUser = guest;
            ReservationId = reservationId;
            _accommodationService = accommodationService;
            _reservationService = reservationService;
            _reschedulingRequestService = reschedulingRequestService;
            
            guestReschedulingRequestFormViewModel = new GuestReschedulingRequestFormViewModel(reservationId, guest, accommodationService,
                reservationService, reschedulingRequestService);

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
            MessageBox.Show("Your request is sent and is now pending.\nWhen it gets accepted, you will be informed.\nYou can see all of your requests on the \"My Requests\" page.", 
                "Request sent", MessageBoxButton.OK, MessageBoxImage.Information);

            NavigationService?.Navigate(new GuestRequestsPage(LoggedInUser, _reschedulingRequestService));
        }

     /*   private void SendRequestClick(object sender, RoutedEventArgs e)
        {
            if (NewStart.SelectedDate == null || NewEnd.SelectedDate == null)
            {
                MessageBox.Show("Choose new start and end dates.");
                return;
            }

            var newStart = NewStart.SelectedDate.Value.Date;
            var newEnd = NewEnd.SelectedDate.Value.Date;
            var reservation = _reservationService.GetReservationById(ReservationId);
            var accommodation = _accommodationService.GetById(reservation.AccommodationId);
            var numberOfDays = (newEnd - newStart).Days + 1; 
            if (newStart > newEnd)
            {
                MessageBox.Show("Start date must be before end date.");
                return;
            }

            if (numberOfDays < accommodation.MinReservationDays)
            {
                MessageBox.Show($"Minimum number of days for this accommodation is {accommodation.MinReservationDays}.");
                return;
            }

            // kreiraj request i sacuvaj
            var request = new ReschedulingRequest
            {
                Id = _reschedulingRequestService.GetNextId(), 
                GuestId = LoggedInUser.Id,
                OwnerId = accommodation.OwnerId,
                ReservationId = reservation.Id,
                AccommodationId = accommodation.Id,
                OldStartDate = OldStart,
                OldEndDate = OldEnd,
                NewStartDate = newStart,
                NewEndDate = newEnd,
                Status = ReschedulingRequest.StatusType.OnHold,
                OwnersComment = "",
                SentAt = DateTime.Now
                
            };
            _reschedulingRequestService.SubmitRequest(request);

            var result = MessageBox.Show(
                "Your request is sent and is now pending.\nWhen it gets accepted, you will be informed.\nYou can see all of your requests on the \"My Requests\" page.\nClick \"Okay\" to be redirected there.",
                "Request sent",
                MessageBoxButton.OKCancel);

            if (result == MessageBoxResult.OK)
            {
                NavigationService.Navigate(new GuestRequestsPage(LoggedInUser,_reschedulingRequestService));
            }
            
                // ako ne, ostani na stranici
            
        }  */
    }   
