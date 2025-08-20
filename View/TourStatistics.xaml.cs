using BookingApp.Model;
using BookingApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BookingApp.View.GuideView
{

    public partial class TourStatistics : Page
    {
        private readonly TourStatisticsViewModel _viewModel;
        public TourStatistics()
        {
            InitializeComponent();
            _viewModel = new TourStatisticsViewModel();
            this.DataContext = _viewModel;
        }

        public void GetMostVisitedTour(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                _viewModel.GetMostVisitedTour();
            }
        }
        public void ChooseTour(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                var tour = button.DataContext as TourTracking;
                if (tour != null)
                    _viewModel.ChooseTour(tour);
            }
        }
    }
}