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
    public TourBooking(Tour selectedTour, User loggedInUser)
    {
        InitializeComponent();
        DataContext = new TourBookingViewModel(selectedTour, loggedInUser);
    }
}