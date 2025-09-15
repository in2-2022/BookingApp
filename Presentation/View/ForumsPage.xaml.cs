using System.Windows.Controls;
using System.Windows.Forms.VisualStyles;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View;

public partial class ForumsPage:Page
{
    public User LoggedInUser;
    public ForumsPage(User user)
    {
        InitializeComponent();
        LoggedInUser = user;
        DataContext = new ForumsViewModel(user);
    }  
}