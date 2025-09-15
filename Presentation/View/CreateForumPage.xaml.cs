using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View;

public partial class CreateForumPage: Page
{
    public User LoggedInUser;
    public CreateForumPage(User user)
    {
        InitializeComponent();
        LoggedInUser = user;
        DataContext = new CreateForumPageViewModel(user);
    }
}