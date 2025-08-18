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
    /// Interaction logic for YourToursMenu.xaml
    /// </summary>
    public partial class YourToursMenu : Page
    {
        public YourToursMenu()
        {
            InitializeComponent();
        }

        public void GoBackToMainMenu(object sender, RoutedEventArgs e)
        {
            GuideOverview guideOverview = new GuideOverview();
            NavigationService.GoBack();
        }

        public void OpenLiveTour(object sender, RoutedEventArgs e)
        {
            LiveTour liveTour = new LiveTour();
            NavigationService.Navigate(liveTour);
        }




    }
}