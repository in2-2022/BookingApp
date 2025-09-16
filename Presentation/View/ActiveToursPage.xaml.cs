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
using DTO = BookingApp.Services.Dtos;


namespace BookingApp.Presentation.View;

public partial class ActiveToursPage : Page
{
    public ActiveToursPage(int touristId)
    {
        InitializeComponent();

        // Povezujemo ViewModel sa DataContext-om
        DataContext = new ActiveToursPageViewModel(touristId, this.NavigationService);

    }
}