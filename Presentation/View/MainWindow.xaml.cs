using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;

namespace BookingApp.Presentation.View
{
    public partial class MainWindow : Window
    {
        public User CurrentUser { get; }

        public MainWindow(User user)
        {
            InitializeComponent();
            CurrentUser = user;

            // Početna stranica nakon logina
            if (CurrentUser.Role == User.UserRole.Tourist)
            {
                MainFrame.Navigate(new TouristOverview(CurrentUser));
            }
        }
    }
}
