using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class CompletedToursPage : Page
{
    private readonly int _touristId;
    private readonly TourService _tourService;

    public CompletedToursPage(int touristId)
    {
        InitializeComponent();
        _touristId = touristId;
        _tourService = new TourService();

        LoadCompletedTours();
    }

    private void LoadCompletedTours()
    {
        List<Tour> completedTours = _tourService.GetCompletedToursForTourist(_touristId);
        CompletedToursList.ItemsSource = completedTours;
    }

    private void RateTour_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        var selectedTour = button?.Tag as Tour;
        if (selectedTour == null) return;

        TourReviewForm reviewForm = new TourReviewForm(selectedTour.Id, _touristId);
        this.NavigationService.Navigate(reviewForm);
    }
}