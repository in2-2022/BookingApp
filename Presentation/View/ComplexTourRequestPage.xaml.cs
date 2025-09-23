using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;
using BookingApp.Services;

namespace BookingApp.Presentation.View
{
    public partial class ComplexTourRequestPage : Page
    {
        private readonly ComplexTourRequestPageViewModel _viewModel;
        
        private readonly UserService _userService;
        
        private readonly User _user;
    

        public ComplexTourRequestPage(MyRequestsPageViewModel.ComplexTourRequestDummy complexRequest, int touristId)
        {
            InitializeComponent();
            
            _userService = new UserService();
            
            _user = _userService.GetUserById(touristId);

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
                var createPage = new CreateTourRequestPage(_user);
                this.NavigationService?.Navigate(createPage);
            };

            DataContext = _viewModel;
        }
    }
}