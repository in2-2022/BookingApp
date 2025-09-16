using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel;

public class TouristHomePageViewModel : ViewModelBase
{
    private string _welcomeMessage;
    public string WelcomeMessage
    {
        get => _welcomeMessage;
        set => SetProperty(ref _welcomeMessage, value);
    }

    public TouristHomePageViewModel(string username)
    {
        WelcomeMessage = $"Welcome, {username}!";
    }
}