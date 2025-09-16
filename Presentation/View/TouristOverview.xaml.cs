using System.Windows;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View
{
    public partial class TouristOverview : Window
    {
        public TouristOverview(User user)
        {
            InitializeComponent();
            DataContext = new TouristOverviewViewModel(user);
        }
    }
}
