using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View;

public partial class ForumDetailPage:Page
{
    public User LoggedInUser;
    public ForumDetailPage(int forumId, User user)
    {
        InitializeComponent();
        LoggedInUser = user;
        DataContext = new ForumDetailViewModel(forumId, user);
    }
}