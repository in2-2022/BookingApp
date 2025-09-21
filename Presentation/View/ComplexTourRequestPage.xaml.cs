using System.Windows.Controls;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View
{
    public partial class ComplexTourRequestPage : Page
    {
        private readonly ComplexTourRequestPageViewModel _viewModel;

        public ComplexTourRequestPage(MyRequestsPageViewModel.ComplexTourRequestDummy complexRequest, int touristId)
        {
            InitializeComponent();

            _viewModel = new ComplexTourRequestPageViewModel(complexRequest);

            // Delegat za navigaciju nazad
            _viewModel.GoBackAction = () =>
            {
                if (this.NavigationService?.CanGoBack == true)
                    this.NavigationService.GoBack();
            };
            
            // Povezivanje navigacije na CreateTourRequestPage
            _viewModel.NavigateToCreateTourRequestPage = () =>
            {
                var createPage = new CreateTourRequestPage(touristId);
                this.NavigationService?.Navigate(createPage);
            };

            DataContext = _viewModel;
        }
    }
}