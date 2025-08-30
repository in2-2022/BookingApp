using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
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

        AddTourist(dto);
        ShowOtherVisitors(dto, _touristId);
    }

    private void AddTourist(TourRealizationDto dto)
    {
        var tourRealization = dto.Original;

        if (!tourRealization.StartVisitorsIds.Contains(_touristId))
        {
            tourRealization.StartVisitorsIds.Add(_touristId);
            _tourRealizationService.UpdateTourRealization(tourRealization);
            MessageBox.Show($"You joined tour: {dto.TourName}");
        }
        else
        {
            MessageBox.Show($"You have successfully joined the tour: {dto.TourName}");
        }
    }

    private void ShowOtherVisitors(TourRealizationDto dto, int touristId)
    {
        var tourRealization = dto.Original;
        var presentVisitors = _tourRealizationService.GetPresentVisitors(tourRealization);
        var otherVisitors = presentVisitors.Where(id => id != touristId).ToList();

        string message = otherVisitors.Count > 0
            ? $"Guide confirmed your presence on tour {dto.TourName}.\nOther tourists present: {string.Join(", ", otherVisitors.Select(id => $"Tourist #{id}"))}"
            : $"Guide confirmed your presence on tour {dto.TourName}.\nNo other tourists are present yet.";

        MessageBox.Show(message);
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        NavigationService.GoBack();
    }
}