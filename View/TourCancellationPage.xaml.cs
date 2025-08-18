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
    /// <summary>
    /// Interaction logic for TourCancellation.xaml
    /// </summary>
    public partial class TourCancellation : Page
    {
        private readonly TourCancellationViewModel _viewModel;
        public TourCancellation()
        {
            _viewModel = new TourCancellationViewModel();
            this.DataContext = _viewModel;
            InitializeComponent();
        }

        private void CancelTour(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                var tour = btn.DataContext as TourTracking;
                if (tour != null)
                    _viewModel.CancelTour(tour);
            }
        }
    }
}