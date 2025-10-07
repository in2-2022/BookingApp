using System.Linq;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Repository;
using BookingApp.Serializer;

namespace BookingApp.Presentation.View
{
    public partial class ComplexTourPartsPage : Page
    {
        private readonly int _requestId;

        public ComplexTourPartsPage(int requestId)
        {
            InitializeComponent();
            _requestId = requestId;
            LoadParts();
        }

        private void LoadParts()
        {
            var repository = new ComplexTourRequestRepository();
            var request = repository.GetById(_requestId);

            if (request != null && request.Parts != null)
            {
                PartsList.ItemsSource = request.Parts;
            }
        }
        
        private void BackButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }


    }
}