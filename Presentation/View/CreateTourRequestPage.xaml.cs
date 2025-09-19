using System;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Presentation.ViewModel;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class CreateTourRequestPage : Page
{
    public CreateTourRequestPage()
    {
        InitializeComponent();
        DataContext = new CreateTourRequestPageViewModel();
    }
}