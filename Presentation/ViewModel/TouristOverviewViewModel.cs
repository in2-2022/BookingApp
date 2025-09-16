using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Presentation.View;
using BookingApp.Services;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel;
public class TouristOverviewViewModel : ViewModelBase
{
    private readonly User _loggedInUser;
    private readonly TourService _tourService;

    private Page _currentPage;
    public Page CurrentPage
    {
        get => _currentPage;
        set => SetProperty(ref _currentPage, value);
    }

    public ICommand NavigateHomeCommand { get; }
    public ICommand NavigateProfileCommand { get; }
    public ICommand NavigateSearchCommand { get; }
    public ICommand NavigateCompletedToursCommand { get; }
    public ICommand NavigateActiveToursCommand { get; }
    public ICommand NavigateMyRequestsCommand { get; }

    public TouristOverviewViewModel(User user)
    {
        _loggedInUser = user;
        _tourService = new TourService();

        // inicijalna stranica
        CurrentPage = new TouristHomePage(_loggedInUser);

        // komande
        NavigateHomeCommand = new RelayCommand(_ => CurrentPage = new TouristHomePage(_loggedInUser));
        NavigateProfileCommand = new RelayCommand(_ => CurrentPage = new TouristProfilePage(_loggedInUser));
        NavigateSearchCommand = new RelayCommand(_ =>
        {
            CurrentPage = new SearchTourPage(_loggedInUser);
        });

        NavigateCompletedToursCommand = new RelayCommand(_ => CurrentPage = new CompletedToursPage(_loggedInUser.Id));
        NavigateActiveToursCommand = new RelayCommand(_ => CurrentPage = new ActiveToursPage(_loggedInUser.Id));
        NavigateMyRequestsCommand = new RelayCommand(_ => CurrentPage = new MyRequestsPage(_loggedInUser.Id));
    }
}