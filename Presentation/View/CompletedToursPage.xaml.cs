using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class CompletedToursPage : Page
{
    public CompletedToursPage(int touristId)
    {
        InitializeComponent();

        var vm = new CompletedToursPageViewModel(touristId);

        // Poveži navigaciju iz VM sa NavigationService od Page-a
        vm.NavigateToReviewForm = tour =>
        {
            var reviewForm = new TourReviewForm(tour.Id, touristId);
            this.NavigationService?.Navigate(reviewForm);
        };

        vm.GoBackAction = () =>
        {
            if (this.NavigationService?.CanGoBack == true)
                this.NavigationService.GoBack();
        };

        DataContext = vm;
    }
}