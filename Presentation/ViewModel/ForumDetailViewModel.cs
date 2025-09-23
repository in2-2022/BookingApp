using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.Services;
using BookingApp.Services.Dtos;
using BookingApp.Model;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel;

public class ForumDetailViewModel : ViewModelBase
{
    private readonly ForumService _forumService;
    private readonly ForumCommentService _commentService;
    private readonly UserService _userService;
    private readonly User _loggedInUser;
    private Forum _forum;

    public string ForumName { get; set; }
    public string ForumLocation { get; set; }
    
    public string ForumStatus { get; set; }
    public bool IsForumOpen => _forum.Status == Forum.ForumStatus.Open;
    public bool IsTooLong => !string.IsNullOrEmpty(NewCommentText) && NewCommentText.Length > 300;
    public bool IsUseful { get; set; }
    public ObservableCollection<ForumCommentDto> Comments { get; set; }
    private string _newCommentText;
    public string NewCommentText
    {
        get => _newCommentText;
        set
        {
            if (SetProperty(ref _newCommentText, value))
            {
                OnPropertyChanged(nameof(CanSubmitComment));
                OnPropertyChanged(nameof(IsTooLong));
            }
        }
    }

    public bool CanSubmitComment => !string.IsNullOrWhiteSpace(NewCommentText) && !IsTooLong;

    
    public bool CanCloseForum => _forum.CreatorId == _loggedInUser.Id 
                                 && _forum.Status == Forum.ForumStatus.Open;

    public ICommand CloseForumCommand { get; }
    public ICommand SubmitCommentCommand { get; }

    public ForumDetailViewModel(int forumId, User user)
    {
        _forumService = new ForumService();
        _commentService = new ForumCommentService();
        _userService = new UserService();
        _loggedInUser = user;
        _forum = _forumService.GetForumById(forumId);

        ForumName = _forum.Name;
        ForumLocation = _forum.Location;
        IsUseful = _forum.IsUseful;
        ForumStatus = _forum.Status.ToString();
        
        LoadComments();
        
        CloseForumCommand = new RelayCommand(_ => CloseForum());
        SubmitCommentCommand = new RelayCommand(_ => SubmitComment(), _ => CanSubmitComment);
    }
    
    private void LoadComments()
    {
        var comments = _commentService.GetByForumId(_forum.Id)
            .Select(c => new ForumCommentDto
            {
                Id = c.Id,
                Text = c.Text,
                UserType = c.UserType.ToString(),
                UserName = GetUserName(c.UserId),
                CreationTime = c.CreationTime.ToString("yyyy-MM-dd"),
                IsHighlighted = c.IsHighlighted,
                UserIcon = c.UserType == "Owner"
                    ? "../../Resources/Images/key.png"
                    : (c.IsHighlighted ? "../../Resources/Images/placeholder.png" : null),
                IsReported = c.IsReported,
                ReportCount = c.ReportCount
            });
        Comments = new ObservableCollection<ForumCommentDto>(comments);
        OnPropertyChanged(nameof(Comments));
        OnPropertyChanged(nameof(IsUseful));
        
    }
    
    private void SubmitComment()
    {
        var newComment = _commentService.AddComment(_forum.Id, _loggedInUser.Id, NewCommentText);

        if (newComment != null)
        {
            MessageBox.Show("Comment added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            NewCommentText = string.Empty;
            OnPropertyChanged(nameof(NewCommentText));
            
            // ponovo povuci forum jer je mozda promenjen IsUseful
            _forum = _forumService.GetForumById(_forum.Id);
            IsUseful = _forum.IsUseful;
            LoadComments(); // refresh
        }
        else
        {
            MessageBox.Show("Forum is closed. You cannot comment.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    
    
    
    private void CloseForum()
    {
        var question =
            MessageBox.Show("Are You sure You want to close this forum?\nComments will be disabled if You close it.",
                "Forum Closing", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (question == DialogResult.Yes)
        {
            _forumService.CloseForum(_forum.Id, _loggedInUser.Id);
            MessageBox.Show("Forum closed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            OnPropertyChanged(nameof(CanCloseForum)); //  vidljivost forum dugmeta
            OnPropertyChanged(nameof(IsForumOpen));
            OnPropertyChanged(nameof(ForumStatus));
        }
    }
    
    private string GetUserName(int userId)
    {
            var user = _userService.GetUserById(userId);
            return user?.Username;
       
    }
}