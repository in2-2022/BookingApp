using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;

namespace BookingApp.Presentation.View;

public partial class TouristProfilePage : Page
{
    public TouristProfilePage()
    {
        InitializeComponent();
    }
    
    public User LoggedInUser { get; set; }

    public TouristProfilePage(User loggedInUser)
    {
        InitializeComponent();
        LoggedInUser = loggedInUser;

        LoadUserData();
    }

    private void LoadUserData()
    {
        if (LoggedInUser != null)
        {
            // Prikazujemo Username u TextBlock
            NameText.Text = LoggedInUser.Username;
        }
    }
    
    
    private void LogoutClick(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show(
            "Are you sure you want to log out?",
            "Confirm log out",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question
        );

        if (result == MessageBoxResult.Yes)
        {
            Window parentWindow = Window.GetWindow(this);
            var loginWindow = new SignInForm(); 
            loginWindow.Show();
            parentWindow.Close();
        }
        // Ako je izbrano No, ne radimo nista
    }
}