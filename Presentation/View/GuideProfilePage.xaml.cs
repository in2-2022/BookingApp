using BookingApp.Model;
using BookingApp.ViewModels;
using System;
using System.Windows.Controls;

namespace BookingApp.Views
{
    public partial class GuideProfilePage : UserControl
    {
        public GuideProfilePage(User currentUser, Action navigateToLiveTour = null, Action<ActiveTourViewModel> navigateToManageTour = null)
        {
            InitializeComponent();
            var viewModel = new GuideProfilePageViewModel(currentUser);
            
            // Pass navigation callbacks to ViewModel
            if (navigateToLiveTour != null)
            {
                viewModel.NavigateToLiveTour = navigateToLiveTour;
            }
            
            if (navigateToManageTour != null)
            {
                viewModel.NavigateToManageTour = navigateToManageTour;
            }
            
            DataContext = viewModel;
        }
        
        public GuideProfilePage() : this(null)
        {
            // Parameterless constructor for XAML designer
        }
    }
}