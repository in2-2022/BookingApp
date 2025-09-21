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
    public string _forumName { get; set; }
    public string ForumName
    {
        get => _forumName;
        set
        {
            _forumName = value;
            OnPropertyChanged(nameof(ForumName));
            OnPropertyChanged(nameof(IsForumNameTooLong));
            OnPropertyChanged(nameof(CanSubmit));
        }
    }
    public string _firstComment{get;set;}

    public string FirstComment
    {
        get => _firstComment;
        set
        {
            _firstComment = value;
            OnPropertyChanged(nameof(FirstComment));
            OnPropertyChanged(nameof(IsCommentTooLong));
            OnPropertyChanged(nameof(CanSubmit));
        }
    }

// restrikcije
    public bool IsForumNameTooLong => !string.IsNullOrEmpty(ForumName) && ForumName.Length > 40;
    public bool IsCommentTooLong => !string.IsNullOrEmpty(FirstComment) && FirstComment.Length > 300;

// dugme dostupno samo ako su sve validno
    public bool CanSubmit => 
        !string.IsNullOrWhiteSpace(ForumName) && 
        !string.IsNullOrWhiteSpace(FirstComment) &&
        !IsForumNameTooLong && 
        !IsCommentTooLong;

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

        SubmitCommand = new RelayCommand(_ => CreateForum(), _ => CanSubmit);
    }

    private void CreateForum()
    {
        var guestId = _loggedInUser.Id; 
        var forum = _forumService.OpenForum(ForumName, SelectedLocation, guestId, FirstComment);

        MessageBox.Show("Forum created successfully!", "Success");
        GuestOverview.MainFrameInstance.Navigate(new ForumDetailPage(forum.Id, _loggedInUser));
    }
    
}