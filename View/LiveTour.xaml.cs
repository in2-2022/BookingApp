using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;


namespace BookingApp.View.GuideView
{
    /// <summary>
    /// Interaction logic for LiveTour.xaml
    /// </summary>
    public partial class LiveTour : Page
    {
        private readonly LiveTourViewModel _viewModel;
        public LiveTour()
        {
            InitializeComponent();
            _viewModel = new LiveTourViewModel();
            this.DataContext = _viewModel;
        }

        public void GoBackToMainMenu(object sender, RoutedEventArgs e)
        {
            YourToursMenu yourToursMenu = new YourToursMenu();
        }

    }

}