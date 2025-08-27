using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class MyRequestsPage : Page
{
    private readonly TourRequestService _service;
    private readonly int _touristId; // aktivni korisnik (turista)

    public MyRequestsPage(int touristId)
    {
        InitializeComponent();
        _service = new TourRequestService();
        _touristId = touristId;

        LoadRequests();
    }
    
    private void LoadRequests()
    {
        List<TourRequest> requests = _service.GetByTouristId(_touristId);

        RequestsList.ItemsSource = requests;
    }
 

    private void CreateNewRequest_Click(object sender, RoutedEventArgs e)
    {
        // Navigacija na stranicu za kreiranje novog zahteva
        NavigationService?.Navigate(new CreateTourRequestPage(_touristId));       
    }
}