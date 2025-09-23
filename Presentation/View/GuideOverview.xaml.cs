using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Navigation;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Presentation.View;
using BookingApp.View.GuideView;
using BookingApp.Views;
using BookingApp.ViewModels;

namespace BookingApp.View
{
    public partial class GuideOverview : Window
    {
        public User LoggedInUser { get; set; }
        private bool isDrawerOpen = false;

        public GuideOverview()
        {
            InitializeComponent();
            LoadProfilePage();
        }

        public GuideOverview(User user)
        {
            LoggedInUser = user;
            InitializeComponent();
            LoadProfilePage();
        }

        private void LoadProfilePage()
        {
            MainContent.Navigate(new GuideProfilePage(
                LoggedInUser, 
                // Callback for StartNewTour button - navigates to LiveTour
                navigateToLiveTour: () => {
                    MainContent.Content = new LiveTour();
                    UpdateCurrentPageIndicator("Live Tour Management");
                    UpdateActiveButton(LiveTourButton);
                },
                // Callback for ManageTour buttons in tour cards - also navigates to LiveTour
                navigateToManageTour: (tourViewModel) => {
                    MainContent.Content = new LiveTour();
                    UpdateCurrentPageIndicator("Live Tour Management");
                    UpdateActiveButton(LiveTourButton);
                }
            ));
            UpdateCurrentPageIndicator("Guide Profile");
            UpdateActiveButton(ProfilePageButton);
        }

        private void ToggleMenu_Click(object sender, RoutedEventArgs e)
        {
            if (isDrawerOpen)
            {
                CloseDrawer();
            }
            else
            {
                OpenDrawer();
            }
        }

        private void CloseDrawer_Click(object sender, RoutedEventArgs e)
        {
            CloseDrawer();
        }

        private void OpenDrawer()
        {
            isDrawerOpen = true;
            var storyboard = (Storyboard)FindResource("OpenDrawer");
            storyboard.Begin();
        }

        private void CloseDrawer()
        {
            isDrawerOpen = false;
            var storyboard = (Storyboard)FindResource("CloseDrawer");
            storyboard.Begin();

            // Return focus to menu button for accessibility
            MenuToggleButton.Focus();
        }

        private void ProfilePage_Click(object sender, RoutedEventArgs e)
        {
            LoadProfilePage();
            CloseDrawer();
        }

        private void AddTour_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new TourAdder());
            UpdateCurrentPageIndicator("Create New Tour");
            UpdateActiveButton(sender as Button);
            CloseDrawer();
        }

        private void LiveTour_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new LiveTour();
            UpdateCurrentPageIndicator("Live Tour Management");
            UpdateActiveButton(sender as Button);
            CloseDrawer();
        }

        private void TourReviewReport_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new TourReviews());
            UpdateCurrentPageIndicator("Tour Reviews");
            UpdateActiveButton(sender as Button);
            CloseDrawer();
        }

        private void TourCancellation_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new TourCancellation());
            UpdateCurrentPageIndicator("Tour Cancellations");
            UpdateActiveButton(sender as Button);
            CloseDrawer();
        }

        private void TourStatistics_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new TourStatistics());
            UpdateCurrentPageIndicator("Tour Statistics");
            UpdateActiveButton(sender as Button);
            CloseDrawer();
        }

        private void TourRequestStatistics_Click(object sender, RoutedEventArgs e)
        {
            string csvPath = "C:\\Users\\Marko\\Desktop\\Projekat\\sims-in-2025-group-1-team-c\\Resources\\Data\\tour-requests.csv"; // Update this path
            MainContent.Navigate(new TourRequestStatistics(LoggedInUser, true, csvPath));
            UpdateCurrentPageIndicator("Tour Request Statistics");
            UpdateActiveButton(sender as Button);
            CloseDrawer();
        }

        private void TourRequestApproval_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new TourRequestsApproval());
            UpdateCurrentPageIndicator("Tour Request Approval");
            UpdateActiveButton(sender as Button);
            CloseDrawer();
        }

        private void ComplexTourSegment_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new ComplexTourSegmentPage());
            UpdateCurrentPageIndicator("Complex Tour Segments");
            UpdateActiveButton(sender as Button);
            CloseDrawer();
        }

        private void SignOut_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to sign out?",
                "Confirm Sign Out",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Navigate back to your login window
                var loginWindow = new SignInForm(); // Replace with your actual login window class
                loginWindow.Show();
                this.Close();
            }
        }

        private void UpdateCurrentPageIndicator(string pageTitle)
        {
            if (CurrentPageIndicator != null)
            {
                CurrentPageIndicator.Text = pageTitle;

                // Update window title for accessibility
                this.Title = $"Guide Overview - {pageTitle}";
            }
        }

        private void UpdateActiveButton(Button activeButton)
        {
            // Reset all navigation button backgrounds
            ResetButtonStyles();

            // Highlight the active button
            if (activeButton != null)
            {
                activeButton.Background = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(52, 152, 219)); // #3498DB
            }
        }

        private void ResetButtonStyles()
        {
            if (ProfilePageButton != null) ProfilePageButton.Background = System.Windows.Media.Brushes.Transparent;
            if (AddTourButton != null) AddTourButton.Background = System.Windows.Media.Brushes.Transparent;
            if (LiveTourButton != null) LiveTourButton.Background = System.Windows.Media.Brushes.Transparent;
            if (TourReviewButton != null) TourReviewButton.Background = System.Windows.Media.Brushes.Transparent;
            if (TourStatisticsButton != null) TourStatisticsButton.Background = System.Windows.Media.Brushes.Transparent;
            if (TourRequestStatisticsButton != null) TourRequestStatisticsButton.Background = System.Windows.Media.Brushes.Transparent;
            if (TourCancellationButton != null) TourCancellationButton.Background = System.Windows.Media.Brushes.Transparent;
            if (TourRequestApprovalButton != null) TourRequestApprovalButton.Background = System.Windows.Media.Brushes.Transparent;
            if (ComplexTourSegmentButton != null) ComplexTourSegmentButton.Background = System.Windows.Media.Brushes.Transparent;
        }

        protected override void OnKeyDown(System.Windows.Input.KeyEventArgs e)
        {
            // Handle keyboard shortcuts
            if (e.Key == System.Windows.Input.Key.Escape && isDrawerOpen)
            {
                CloseDrawer();
                e.Handled = true;
            }
            else if (e.Key == System.Windows.Input.Key.M &&
                     (System.Windows.Input.Keyboard.Modifiers & System.Windows.Input.ModifierKeys.Alt) == System.Windows.Input.ModifierKeys.Alt)
            {
                ToggleMenu_Click(this, new RoutedEventArgs());
                e.Handled = true;
            }

            base.OnKeyDown(e);
        }
    }
}