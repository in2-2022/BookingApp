using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Services;

namespace BookingApp.Presentation.View
{
    public partial class ReschedulingRequestsPage
    {
        private readonly ReservationService _reservationService;
        private readonly ManageRequestService _manageRequestService;
        public User LoggedInUser { get; set; }
        public ObservableCollection<ManageRequestViewModel> Requests { get; set; }

        public ReschedulingRequestsPage(User user)
        {
            InitializeComponent();
            _reservationService = new ReservationService();
            _manageRequestService = new ManageRequestService();
            LoggedInUser = user;

            Requests = new ObservableCollection<ManageRequestViewModel>(
                _manageRequestService.GetPendingRequestsForOwner(LoggedInUser.Id)
                    .Select(r => new ManageRequestViewModel(r, _reservationService))
            );

            DataContext = this;
        }

        public void Approve(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int requestId)
            {
                var request = _manageRequestService.GetByManageRequestId(requestId);
                _manageRequestService.AcceptRequest(request);

                var vm = Requests.FirstOrDefault(r => r.ManageRequestId == request.Id);
                if (vm != null)
                    vm.Status = ManageRequest.StatusType.Accept; // update UI
            }
        }

        public void Reject(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int requestId)
            {
                var popup = new RejectCommentWindow
                {
                    Owner = Window.GetWindow(this)
                };
                bool? result = popup.ShowDialog();

                if (result == true)
                {
                    var request = _manageRequestService.GetByManageRequestId(requestId);

                    var vm = Requests.FirstOrDefault(r => r.ManageRequestId == request.Id);
                    if (vm != null)
                    {
                        vm.Comment = string.IsNullOrWhiteSpace(popup.Comment) ? null : popup.Comment;
                        vm.Status = ManageRequest.StatusType.Decline;
                    }

                    _manageRequestService.DeclineRequest(request, popup.LeaveComment ? popup.Comment : null);
                    
                    DataContext = null;
                    DataContext = this;
                }
            }
        }
    }
}
