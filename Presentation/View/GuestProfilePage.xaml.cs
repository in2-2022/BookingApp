using System.Windows;
using System.Windows.Controls;
using BookingApp.Services;
using BookingApp.Repository;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View;

public partial class GuestProfilePage:Page
{
    private readonly OwnerRatingService _ownerRatingService;
    private readonly GuestRatingService _guestRatingService;
    private readonly User LoggedInUser;

    public GuestProfilePage(User loggedInUser, GuestRatingService guestRatingService)
    {
        InitializeComponent();
        LoggedInUser = loggedInUser;
        //_ownerRatingService = ownerRatingService;
        _guestRatingService = guestRatingService;
        
        
        var vm = new GuestProfilePageViewModel(loggedInUser, guestRatingService);
        vm.OnLogout = () =>
        {
            var result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm log out",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Window parentWindow = Window.GetWindow(this);
                var loginWindow = new SignInForm();
                loginWindow.Show();
                parentWindow.Close();
            }
        };

        DataContext = vm;
        
        // Učitaj podatke u desni panel
       // NameText.Text = $"{LoggedInUser.Username}";

        //LoadRatings();
    }

  /*  private void LoadRatings()
    {
        var ratings = _guestRatingService.GetRatingsForProfile(LoggedInUser.Id);
        ReviewsListView.ItemsSource = ratings;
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
    }  */
}