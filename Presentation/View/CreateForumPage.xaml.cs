using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View;

public partial class CreateForumPage: Page
{
    public User LoggedInUser;
    public CreateForumPageViewModel VM => DataContext as CreateForumPageViewModel;
    public CreateForumPage(User user)
    {
        InitializeComponent();
        LoggedInUser = user;
        DataContext = new CreateForumPageViewModel(user);
        VM.CommentTextBox = CommentBox;
        VM.NameTextBox = NameBox;
        VM.LocationComboBox = LocationBox;

    }
    public void StartDemoFromOverview()
    {
        VM.StartDemo();
    }

    public void StopDemoFromOverview()
    {
        VM.StopDemo();
    }
}