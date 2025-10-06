using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Repository;

namespace BookingApp.Presentation.View
{
    public partial class ComplexRequestsPage : Page
    {
        private readonly int _touristId;
        private readonly ComplexTourRequestRepository _repository;

        public ComplexRequestsPage(int touristId)
        {
            InitializeComponent();
            _touristId = touristId;
            _repository = new ComplexTourRequestRepository();
            LoadComplexRequests();
        }

        private void LoadComplexRequests()
        {
            List<ComplexTourRequest> requests = _repository.GetByTouristId(_touristId);
            ComplexRequestsList.ItemsSource = requests;
        }

        private void CreateNewComplexRequest_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            NavigationService?.Navigate(new CreateComplexRequestPage(_touristId));
        }

        private void ViewAllParts_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int requestId)
            {
                // Otvaramo stranicu sa svim delovima složene ture
                NavigationService?.Navigate(new ComplexTourPartsPage(requestId));
            }
        }
    }
}