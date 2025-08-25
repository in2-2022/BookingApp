using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Repository;

namespace BookingApp.Presentation.View;

public partial class ActiveToursPage : Page
{
    private readonly TourRealizationRepository _tourRealizationRepository;
    private readonly int _touristId;

    public ActiveToursPage(int touristId)
    {
        InitializeComponent();
        _tourRealizationRepository = new TourRealizationRepository();
        _touristId = touristId;

        LoadActiveTours();
    }

    private void LoadActiveTours()
    {
        List<TourRealization> allTours = _tourRealizationRepository.GetAll();
            
        var activeTours = allTours
            .Where(t => t.IsActive && t.StartVisitorsIds.Contains(_touristId))
            .ToList();

        ActiveToursListBox.ItemsSource = activeTours;
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        NavigationService.GoBack();
    }
    
}