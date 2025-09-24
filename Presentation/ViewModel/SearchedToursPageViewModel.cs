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
        
        // Dummy podaci za testiranje
        Tours.Add(new Tour
        {
            Name = "Colosseum Guided Tour",
            Location = new BookingApp.Model.Location("Rome", "Italy"),
            Description = "Explore the Colosseum with a professional guide and learn about the history of Ancient Rome.",
            Language = Language.English,
            MaxNumberOfTourists = 25,
            DurationInHours = 2.5
        });
        
        Tours.Add(new Tour
        {
            Name = "Venice Gondola Experience",
            Location = new BookingApp.Model.Location("Venice", "Italy"),
            DurationInHours = 1,
            Language = Language.Italian,
            MaxNumberOfTourists = 6,
        });
        
        Tours.Add(new Tour
        {
            Name = "Florence Art & History Walk",
            Location = new BookingApp.Model.Location("Florence", "Italy"),
            DurationInHours = 3,
            Language = Language.English,
            MaxNumberOfTourists = 15,
        });
        
        Tours.Add(new Tour
        {
            Name = "Naples Pizza Tasting Tour",
            Location = new BookingApp.Model.Location("Naples", "Italy"),
            DurationInHours = 2,
            Language = Language.Spanish,
            MaxNumberOfTourists = 12,
          
        });
        

        Tours.Add(new Tour
        {
            Name = "Milan Fashion District Tour",
            Location = new BookingApp.Model.Location("Milan", "Italy"),
            DurationInHours = 4,
            Language = Language.French,
            MaxNumberOfTourists = 20,
            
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