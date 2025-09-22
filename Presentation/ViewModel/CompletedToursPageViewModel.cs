using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel;

public class CompletedToursPageViewModel : ViewModelBase
{
    private readonly int _touristId;
    private readonly TourService _tourService;

    public ObservableCollection<Tour> CompletedTours { get; set; }

    // Commands
    public ICommand RateTourCommand { get; }
    public ICommand BackCommand { get; }
    
    public ICommand NavigateSearchCommand { get; set; }
    public ICommand NavigateReservationsCommand { get; set; }
    public ICommand NavigateFeedbackCommand { get; set; }
    public ICommand NavigateRequestsCommand { get; set; }
    
    public ICommand NotificationsCommand { get; }

    // Akcije za navigaciju – View ih popunjava
    public Action<Tour>? NavigateToReviewForm { get; set; }
    public Action? GoBackAction { get; set; }
    
    public Action? NavigateSearchAction { get; set; }
    public Action? NavigateReservationsAction { get; set; }
    public Action? NavigateFeedbackAction { get; set; }
    public Action? NavigateRequestsAction { get; set; }
    
    public Action? NavigateNotificationsAction { get; set; }

    public CompletedToursPageViewModel(int touristId)
    {
        _touristId = touristId;
        _tourService = new TourService();

        CompletedTours = new ObservableCollection<Tour>();

        RateTourCommand = new RelayCommand(RateTour);
        BackCommand = new RelayCommand(_ => GoBack());
        
        NotificationsCommand = new RelayCommand(_ => NavigateNotificationsAction?.Invoke());
        NavigateSearchCommand = new RelayCommand(_ => NavigateSearchAction?.Invoke());
        NavigateReservationsCommand = new RelayCommand(_ => NavigateReservationsAction?.Invoke());
        NavigateFeedbackCommand = new RelayCommand(_ => NavigateFeedbackAction?.Invoke());
        NavigateRequestsCommand = new RelayCommand(_ => NavigateRequestsAction?.Invoke());

        LoadCompletedTours();
    }

    private void LoadCompletedTours()
    {
        var completedTours = _tourService.GetCompletedToursForTourist(_touristId);
        CompletedTours.Clear();
        foreach (var tour in completedTours)
            CompletedTours.Add(tour);
    }

    private void RateTour(object? parameter)
    {
        var tour = parameter as Tour;
        if (tour == null) return;

        NavigateToReviewForm?.Invoke(tour);
    }

    private void GoBack()
    {
        GoBackAction?.Invoke();
    }
}
