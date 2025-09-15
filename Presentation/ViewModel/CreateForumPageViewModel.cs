using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Navigation;
using BookingApp.Commands;
using BookingApp.Services;
using BookingApp.Model;
using BookingApp.Presentation.View;

namespace BookingApp.Presentation.ViewModel;

public class CreateForumPageViewModel:BaseViewModel
{
    private readonly ForumService _forumService;
    private readonly AccommodationService _accommodationService;
    private readonly User _loggedInUser;

    public ObservableCollection<string> Locations { get; set; }
    public string SelectedLocation { get; set; }
    public string ForumName { get; set; }
    public string FirstComment { get; set; }

    public ICommand SubmitCommand { get; }

    public CreateForumPageViewModel(User user)
    {
        _forumService = new ForumService();
        _accommodationService = new AccommodationService();
        _loggedInUser = user;

        Locations = new ObservableCollection<string>(
            _accommodationService.GetAll()
                .Select(a => $"{a.City}, {a.Country}")
                .Distinct()
        );

        SubmitCommand = new RelayCommand(CreateForum);
    }

    private void CreateForum(object? parameter)
    {
        var guestId = _loggedInUser.Id; 
        var forum = _forumService.OpenForum(ForumName, SelectedLocation, guestId, FirstComment);

        MessageBox.Show("Forum created successfully!", "Success");
        GuestOverview.MainFrameInstance.Navigate(new ForumDetailPage(forum.Id, _loggedInUser));
    }
    
}