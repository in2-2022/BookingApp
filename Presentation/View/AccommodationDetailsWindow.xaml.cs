using BookingApp.Model;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.Presentation.View
{
    public partial class AccommodationDetailsWindow : Window
    {
        public AccommodationDetailsWindow(Accommodation accommodation)
        {
            InitializeComponent();
            DataContext = accommodation; // Bindujemo podatke za prikaz
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        
        private void Details2022_Click(object sender, RoutedEventArgs e)
        {
            var template = (UserControl)this.Resources["Year2022Template"];
            YearDetailsContent.Content = template;
        }
    }
}
