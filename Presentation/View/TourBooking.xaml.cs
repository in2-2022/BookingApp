using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;
using BookingApp.Repository;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class TourBooking : Page
{
    
    public TourBookingViewModel ViewModel { get; }
    public TourBooking(Tour selectedTour)
    {
        InitializeComponent();
        
        // Prosledi parametar u ViewModel
        ViewModel = new TourBookingViewModel(selectedTour);

        
        // Back dugme
        ViewModel.GoBackAction = () =>
        {
            if (this.NavigationService != null && this.NavigationService.CanGoBack)
                this.NavigationService.GoBack();
        };

        DataContext = ViewModel;
    }
}