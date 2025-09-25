using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Windows.Navigation;
using BookingApp.Commands;
using BookingApp.Services;
using BookingApp.Services.Dtos;
using BookingApp.ViewModels;
using BookingApp.Domain;
using BookingApp.Model;
using BookingApp.Presentation.View;

namespace BookingApp.Presentation.ViewModel;

public class ForumsViewModel : BaseViewModel
{
    private readonly ForumService _forumService;

    private readonly User _loggedInUser;
    public ObservableCollection<ForumDto> Forums { get; set; }
    public ObservableCollection<ForumDto> FilteredForums { get; set; }
    public ObservableCollection<string> Locations { get; set; }
    
    private string _selectedLocation;
    public string SelectedLocation
    {
        get => _selectedLocation;
        set
        {
            _selectedLocation = value;
            OnPropertyChanged();
            ApplyFilter();
        }
    }
    public ICommand ViewForumCommand { get; }
    public ICommand CreateForumCommand { get; }
    public ICommand ClearFilterCommand { get; }

    public ForumsViewModel(User user)
    {
        _loggedInUser=user;
        _forumService = new ForumService();
        Forums = new ObservableCollection<ForumDto>(
            _forumService.GetAllForums()
                .Select(f => new ForumDto
                {
                    Id = f.Id,
                    Name = f.Name,
                    Location = f.Location,
                    Status = f.Status.ToString(),
                    IsUseful = f.IsUseful,
                    IsUserCreator = f.CreatorId == _loggedInUser.Id //da li je ulogovani korisnik kreator foruma
                })
        );
        
        // Lokacije za filter
        Locations = new ObservableCollection<string> { "All" };
        foreach (var loc in Forums.Select(f => f.Location).Distinct())
        {
            Locations.Add(loc);
        }

        FilteredForums = new ObservableCollection<ForumDto>(Forums);
        SelectedLocation = "All";

        ViewForumCommand = new RelayCommand(ViewForum);
        CreateForumCommand = new RelayCommand(OpenCreateForumPage);
        ClearFilterCommand = new RelayCommand(_ => SelectedLocation = "All");
    }
    
    private void ApplyFilter()
    {
        FilteredForums.Clear();
        var filtered = SelectedLocation == "All"
            ? Forums
            : Forums.Where(f => f.Location == SelectedLocation);

        foreach (var forum in filtered)
            FilteredForums.Add(forum);
    }

    private void ViewForum(object? parameter)
    {
        if (parameter is ForumDto forum)
        {
            var page = new ForumDetailPage(forum.Id, _loggedInUser);
            GuestOverview.MainFrameInstance.Navigate(page);
        }

    }

    private void OpenCreateForumPage(object? parameter)
    {
        var page = new CreateForumPage(_loggedInUser);
        GuestOverview.MainFrameInstance.Navigate(page);
    }
    
}