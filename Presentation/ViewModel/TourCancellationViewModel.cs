using BookingApp.Model;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BookingApp.ViewModels
{
    internal class TourCancellationViewModel : ViewModelBase
    {
        private readonly TourTrackingService _tourTrackingService;
        private readonly GuideService _guideService;

        public ObservableCollection<TourTracking> TourTrackings { get; set; }

        public TourCancellationViewModel()
        {
            _tourTrackingService = new TourTrackingService();
            _guideService = new GuideService();
            ShowTours();
        }

        public void ShowTours()
        {
            TourTrackings = new ObservableCollection<TourTracking>(_tourTrackingService.GetCancellableTours());
        }

        public bool CanCancelTour(TourTracking tracking)
        {
            if (tracking == null)
                return false;

            // Check if the tour is at least 48 hours (2 days) in the future
            var hoursUntilTour = (tracking.StartDateTime - DateTime.Now).TotalHours;
            return hoursUntilTour >= 48;
        }

        public string GetCancellationValidationMessage(TourTracking tracking)
        {
            if (tracking == null)
                return "No tour selected.";

            var hoursUntilTour = (tracking.StartDateTime - DateTime.Now).TotalHours;

            if (hoursUntilTour < 0)
                return "Cannot cancel a tour that has already started or passed.";

            if (hoursUntilTour < 48)
            {
                var remainingHours = Math.Round(hoursUntilTour, 1);
                return $"Cannot cancel tour. Tours can only be cancelled at least 48 hours in advance.\n" +
                       $"This tour starts in {remainingHours} hours.";
            }

            return string.Empty; // No validation issues
        }

        public bool CancelTour(TourTracking tracking)
        {
            try
            {
                // Validate the cancellation
                if (!CanCancelTour(tracking))
                {
                    var validationMessage = GetCancellationValidationMessage(tracking);
                    MessageBox.Show(validationMessage, "Cannot Cancel Tour", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                // Show confirmation dialog
                var confirmationMessage = $"Are you sure you want to cancel this tour?\n\n";

                var result = MessageBox.Show(confirmationMessage, "Confirm Tour Cancellation",
                    MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);

                if (result != MessageBoxResult.Yes)
                    return false;

                // Perform the cancellation
                _tourTrackingService.Delete(tracking);
                TourTrackings.Remove(tracking);

                // Show success message
                MessageBox.Show($"Tour has been successfully cancelled.\n\n",
                    "Tour Cancelled", MessageBoxButton.OK, MessageBoxImage.Information);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while cancelling the tour:\n\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
    }
}