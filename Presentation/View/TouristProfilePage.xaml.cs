using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View;

public partial class TouristProfilePage : Page
{
    public TouristProfilePage(User loggedInUser)
    {
        InitializeComponent();
        DataContext = new TouristProfilePageViewModel(loggedInUser);
    }
}