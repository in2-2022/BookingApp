using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.Services;
using BookingApp.Services.Dtos;
using DTO = BookingApp.Services.Dtos;


namespace BookingApp.Presentation.View;


public partial class ActiveToursPage : Page
{
    private readonly int _touristId;
    private readonly TourRealizationService _tourRealizationService;
    private readonly TourService _tourService;

    public ActiveToursPage(int touristId)
    {
        InitializeComponent();
        _touristId = touristId;
        _tourRealizationService = new TourRealizationService();
        
        _tourService = new TourService();

        LoadActiveTours();
    }

    private void LoadActiveTours()
    {
        List<TourRealization> activeTours = _tourRealizationService.GetActiveToursForTourist(_touristId);

        var dtoList = new List<TourRealizationDto>();

        foreach (var realization in activeTours)
        {
            var tour = _tourService.GetById(realization.TourId);
            if (tour == null) continue;

            var dto = new TourRealizationDto
            {
                TourName = tour.Name,
                Location = new DTO.Location
                {
                    City = tour.Location.City,
                    Country = tour.Location.Country
                },
                Description = tour.Description,
                CurrentKeyPointName = _tourRealizationService.GetCurrentKeyPointName(realization),
                Original = realization
            };

            dtoList.Add(dto);

            /*var presentVisitors = _tourRealizationService.GetPresentVisitors(realization);
            if (presentVisitors.Contains(_touristId))
            {
                MessageBox.Show(
                    $"Guide confirmed your presence on tour {tour.Name}. " +
                    $"Also present: {string.Join(", ", presentVisitors)}"
                );
            }*/

        }

        ActiveToursList.ItemsSource = dtoList;
    }


    private void JoinTour_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        var dto = button?.Tag as TourRealizationDto;
        if (dto == null) return;

        var tourRealization = dto.Original;

        // 1. Provera da li je turista već prisutan
        if (!tourRealization.StartVisitorsIds.Contains(_touristId))
        {
            // Dodaj turista u listu StartVisitorsIds
            tourRealization.StartVisitorsIds.Add(_touristId);

            // Sačuvaj promene u bazi/datoteci preko servisa
            _tourRealizationService.UpdateTourRealization(tourRealization);

            MessageBox.Show($"You joined tour: {dto.TourName}");
        }
        else
        {
            MessageBox.Show($"You have successfully joined the tour: {dto.TourName}");
        }

        // 2. Prikaz prisutnih turista (ko je vodič dodao)
        var presentVisitors = _tourRealizationService.GetPresentVisitors(tourRealization);

        // Opcionalno filtriranje: ne uključuj samog sebe u listu
        var otherVisitors = presentVisitors.Where(id => id != _touristId).ToList();

        if (otherVisitors.Count > 0)
        {
            MessageBox.Show(
                $"Guide confirmed your presence on tour {dto.TourName}.\n" +
                $"Other tourists present: {string.Join(", ", otherVisitors.Select(id => $"Tourist #{id}"))}"
            );
        }
        else
        {
            MessageBox.Show(
                $"Guide confirmed your presence on tour {dto.TourName}.\n" +
                $"No other tourists are present yet."
            );
        }







        /* var button = sender as Button;
        var selectedTour = button?.Tag as TourRealization;
        if (selectedTour == null) return;

        var tour = _tourRealizationService.GetTour(selectedTour);

        MessageBox.Show($"You joined tour: {tour.Name}");
    */}

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        NavigationService.GoBack();
    }
}