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

    public ObservableCollection<ForumDto> Forums { get; set; }
    private readonly User _loggedInUser;
    public ICommand ViewForumCommand { get; }
    public ICommand CreateForumCommand { get; }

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
                    IsUseful = f.IsUseful
                })
        );

        ViewForumCommand = new RelayCommand(ViewForum);
        CreateForumCommand = new RelayCommand(OpenCreateForumPage);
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