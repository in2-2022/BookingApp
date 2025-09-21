using System;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Presentation.ViewModel;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class CreateTourRequestPage : Page
{
    private readonly CreateTourRequestPageViewModel _viewModel;
    public CreateTourRequestPage(int touristId)
    {
        InitializeComponent();
        _viewModel = new CreateTourRequestPageViewModel(touristId);

        // Povezivanje dugmeta nazad
        _viewModel.GoBackAction = () =>
        {
            if (this.NavigationService?.CanGoBack == true)
                this.NavigationService.GoBack();
        };

        // Navigacija na MyRequestsPage nakon kreiranja requesta
        _viewModel.NavigateToMyRequestsPageAction = () =>
        {
            var page = new MyRequestsPage(touristId);
            this.NavigationService?.Navigate(page);
        };

        DataContext = _viewModel;
    }
}