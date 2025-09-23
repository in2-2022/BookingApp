using System;
using System.Collections.ObjectModel;
using System.Linq;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Presentation.View;
using BookingApp.Services;
using BookingApp.ViewModels;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.Presentation.ViewModel;
public class SearchedToursPageViewModel : ViewModelBase
{
    private readonly TourService _tourService;
    
    

    public ObservableCollection<Tour> Tours { get; set; } = new ObservableCollection<Tour>();
    
    public Action GoBackAction { get; set; }
    
    public Action<Tour> BookTourAction { get; set; }
    
    public Action? NavigateNotificationsAction { get; set; }
    
    public Action? NavigateSearchAction { get; set; }
    public Action? NavigateReservationsAction { get; set; }
    public Action? NavigateFeedbackAction { get; set; }
    public Action? NavigateRequestsAction { get; set; }

    public RelayCommand GoBackCommand { get; }
    
    public RelayCommand BookTourCommand { get; }
    
    public ICommand NotificationsCommand { get; set; }
    
    public ICommand NavigateSearchCommand { get; set; }
    public ICommand NavigateReservationsCommand { get; set; }
    public ICommand NavigateFeedbackCommand { get; set; }
    public ICommand NavigateRequestsCommand { get; set; }

    public SearchedToursPageViewModel(string country, string city, string language, int? numberOfPeople, int? duration)
    {
        _tourService = new TourService();
        
        // Test dummy podataka
        Tours.Add(new Tour
        {
            Name = "Test Tour",
            DurationInHours = 3,
            Language = 0,
            MaxNumberOfTourists = 10,
            /*Location = new Location
            {
                City = "Belgrade",
                Country = "Serbia"
            }*/
        });

        var filteredTours = _tourService.GetAllTours().Where(t =>
            (string.IsNullOrEmpty(country) || t.Location.Country.ToLower().Contains(country.ToLower())) &&
            (string.IsNullOrEmpty(city) || t.Location.City.ToLower().Contains(city.ToLower())) &&
            (string.IsNullOrEmpty(language) || t.Language.ToString().ToLower().Contains(language.ToLower())) &&
            (!numberOfPeople.HasValue || numberOfPeople.Value <= t.MaxNumberOfTourists) &&
            (!duration.HasValue || duration.Value == t.DurationInHours)
        );

        //Tours = new ObservableCollection<Tour>(filteredTours);

        foreach (var tour in filteredTours)
        {
            Tours.Add(tour);
        }

        
        GoBackCommand = new RelayCommand(_ => GoBackAction?.Invoke());
        
        
        // Book This Tour dugme
        BookTourCommand = new RelayCommand(param =>
        {
            if (param is Tour tour)
                BookTourAction?.Invoke(tour);
        });
        
        
        NotificationsCommand = new RelayCommand(_ => NavigateNotificationsAction?.Invoke());
        
        NotificationsCommand = new RelayCommand(_ => NavigateNotificationsAction?.Invoke());
        NavigateSearchCommand = new RelayCommand(_ => NavigateSearchAction?.Invoke());
        NavigateReservationsCommand = new RelayCommand(_ => NavigateReservationsAction?.Invoke());
        NavigateFeedbackCommand = new RelayCommand(_ => NavigateFeedbackAction?.Invoke());
        NavigateRequestsCommand = new RelayCommand(_ => NavigateRequestsAction?.Invoke());

    }
}