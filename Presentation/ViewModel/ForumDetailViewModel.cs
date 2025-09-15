using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.Services;
using BookingApp.Services.Dtos;
using BookingApp.Model;

namespace BookingApp.Presentation.ViewModel;

public class ForumDetailViewModel : BaseViewModel
{
    private readonly ForumService _forumService;
    private readonly ForumCommentService _commentService;
    private readonly UserService _userService;
    private readonly User _loggedInUser;
    private readonly Forum _forum;

    public string ForumName { get; set; }
    public string ForumLocation { get; set; }
    public ObservableCollection<ForumCommentDto> Comments { get; set; }
    
    public bool CanCloseForum => _forum.CreatorId == _loggedInUser.Id 
                                 && _forum.Status == Forum.ForumStatus.Open;

    public ICommand CloseForumCommand { get; }

    public ForumDetailViewModel(int forumId, User user)
    {
        _forumService = new ForumService();
        _commentService = new ForumCommentService();
        _userService = new UserService();
        _loggedInUser = user;
        _forum = _forumService.GetForumById(forumId);

        var forum = _forumService.GetAllForums().First(f => f.Id == forumId);
        ForumName = forum.Name;
        ForumLocation = forum.Location;

        var comments = _commentService.GetByForumId(forumId)
            .Select(c => new ForumCommentDto
            {
                Id = c.Id,
                Text = c.Text,
                UserType = c.UserType.ToString(),
                UserName = GetUserName(c.UserId),
                CreationTime = c.CreationTime.ToString("yyyy-MM-dd")
            });

        Comments = new ObservableCollection<ForumCommentDto>(comments);
        CloseForumCommand = new RelayCommand(_ => CloseForum());
    }
    private void CloseForum()
    {
        _forumService.CloseForum(_forum.Id, _loggedInUser.Id);
        MessageBox.Show("Forum closed successfully!", "Success");
        OnPropertyChanged(nameof(CanCloseForum)); // osveži vidljivost
    }
    
    private string GetUserName(int userId)
    {
            var user = _userService.GetUserById(userId);
            return user?.Username;
       
    }
}