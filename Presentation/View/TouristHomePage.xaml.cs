using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View;

public partial class TouristHomePage : Page
{
    public TouristHomePage(User user)
    {
        InitializeComponent();
        DataContext = new TouristHomePageViewModel(user.Username);
    }
}