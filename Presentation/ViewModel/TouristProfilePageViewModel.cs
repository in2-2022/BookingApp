using System.Windows;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Presentation.View;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel;

public class TouristProfilePageViewModel : ViewModelBase
{
    private string _username;
    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string Role => "Tourist";

    public ICommand LogoutCommand { get; }

    public TouristProfilePageViewModel(User loggedInUser)
    {
        if (loggedInUser != null)
            Username = loggedInUser.Username;

        LogoutCommand = new RelayCommand(_ => Logout());
    }

    private void Logout()
    {
        var result = MessageBox.Show(
            "Are you sure you want to log out?",
            "Confirm log out",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question
        );

        if (result == MessageBoxResult.Yes)
        {
            // Pronađemo trenutni prozor
            var parentWindow = Application.Current.Windows[0]; 
            var loginWindow = new SignInForm();
            loginWindow.Show();
            parentWindow.Close();
        }
    }
}