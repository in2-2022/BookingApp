using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;
using BookingApp.Repository;
using BookingApp.Services;
using BookingApp.Services.Dtos;
using BookingApp.ViewModels;
using DTO = BookingApp.Services.Dtos;


namespace BookingApp.Presentation.View;

public partial class ActiveToursPage : Page
{
    private readonly ActiveToursViewModel _viewModel;
    public ActiveToursPage(int touristId)
    {
        InitializeComponent();
        
        _viewModel = new ActiveToursViewModel(touristId);

        // Back dugme 
        _viewModel.BackAction = () =>
        {
            if (this.NavigationService?.CanGoBack == true)
                this.NavigationService.GoBack();
        };

        DataContext = _viewModel;

    }
}