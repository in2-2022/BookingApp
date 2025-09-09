using BookingApp.ViewModels;
using System.Windows.Controls;

namespace BookingApp.Views
{
    public partial class LiveTour : UserControl
    {
        public LiveTour()
        {
            InitializeComponent();
            DataContext = new LiveTourViewModel();
        }
    }
}