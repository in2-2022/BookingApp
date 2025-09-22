using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Presentation.View;
using BookingApp.Services;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel;


public class AllToursPageViewModel : ViewModelBase
{
    private readonly TourService _tourService;

    // Kolekcija svih tura
    public ObservableCollection<Tour> Tours { get; } = new ObservableCollection<Tour>();

    // Navigacija
    // Navigacija kroz delegat
    public Action GoBackAction { get; set; } 
    public Action<Tour> BookTourAction { get; set; }
    
    public Action? NavigateNotificationsAction { get; set; }
    
    public Action? NavigateSearchAction { get; set; }
    public Action? NavigateReservationsAction { get; set; }
    public Action? NavigateFeedbackAction { get; set; }
    public Action? NavigateRequestsAction { get; set; }

    // Komande
    public ICommand GoBackCommand { get; }
    
    public ICommand NotificationsCommand { get; set; }
    public ICommand BookTourCommand { get; }
    
    public ICommand NavigateSearchCommand { get; set; }
    public ICommand NavigateReservationsCommand { get; set; }
    public ICommand NavigateFeedbackCommand { get; set; }
    public ICommand NavigateRequestsCommand { get; set; }

    public AllToursPageViewModel()
    {
        _tourService = new TourService();

        // Komande
        GoBackCommand = new RelayCommand(_ => GoBackAction?.Invoke());
        BookTourCommand = new RelayCommand(param =>
        {
            if (param is Tour tour)
                BookTourAction?.Invoke(tour);
        });

        NotificationsCommand = new RelayCommand(_ => NavigateNotificationsAction?.Invoke());
        NavigateSearchCommand = new RelayCommand(_ => NavigateSearchAction?.Invoke());
        NavigateReservationsCommand = new RelayCommand(_ => NavigateReservationsAction?.Invoke());
        NavigateFeedbackCommand = new RelayCommand(_ => NavigateFeedbackAction?.Invoke());
        NavigateRequestsCommand = new RelayCommand(_ => NavigateRequestsAction?.Invoke());

        LoadTours();
    }

    private void LoadTours()
    {
        var allTours = _tourService.GetAllTours();
        Tours.Clear();
        foreach (var tour in allTours)
        {
            Tours.Add(tour);
        }
    }
    
    /*private void BookTour(object? param)
    {
        if (param is not Tour selectedTour) return;

        // Dohvati MainWindow i trenutnog korisnika
        if (Application.Current.MainWindow is not MainWindow mainWindow) return;

        // Navigacija na TourBooking
        mainWindow.MainFrame.Navigate(new TourBooking(selectedTour, mainWindow.CurrentUser));
    }*/
}