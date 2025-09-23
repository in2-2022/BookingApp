using System;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.ViewModels;

namespace BookingApp.Views
{
    public partial class GuideProfilePage : UserControl
    {
        public GuideProfilePage(User currentUser, Action navigateToLiveTour = null, Action<ActiveTourViewModel> navigateToManageTour = null)
        {
            InitializeComponent();

            var viewModel = new GuideProfilePageViewModel(currentUser);

            if (navigateToLiveTour != null)
                viewModel.NavigateToLiveTour = navigateToLiveTour;

            if (navigateToManageTour != null)
                viewModel.NavigateToManageTour = navigateToManageTour;

            viewModel.OnLogout = () =>
            {
                var result = MessageBox.Show(
                    "Are you sure you want to log out?",
                    "Confirm log out",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    Window parentWindow = Window.GetWindow(this);
                    var loginWindow = new BookingApp.Presentation.View.SignInForm();
                    loginWindow.Show();
                    parentWindow?.Close();
                }
            };

            DataContext = viewModel;
        }

        public GuideProfilePage() : this(null)
        {
        }
    }
}