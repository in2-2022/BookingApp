using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Model;
using PdfSharp.Fonts;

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
            
            GlobalFontSettings.FontResolver = new MyFontTourist();
        }
    }
}
