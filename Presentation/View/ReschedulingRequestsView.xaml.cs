using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View
{
    public partial class ReschedulingRequestsPage
    {
        private readonly ReservationService _reservationService;
        private readonly ReschedulingRequestService _reschedulingRequestService;
        public User LoggedInUser { get; set; }
        public ObservableCollection<ManageRequestViewModel> Requests { get; set; }

        public ReschedulingRequestsPage(User user)
        {
            InitializeComponent();
            _reservationService = new ReservationService();
            _reschedulingRequestService = new ReschedulingRequestService();
            LoggedInUser = user;

            Requests = new ObservableCollection<ManageRequestViewModel>(
                _reschedulingRequestService.GetPendingRequestsForOwner(LoggedInUser.Id)
                    .Select(r => new ManageRequestViewModel(r, _reservationService))
            );

            DataContext = this;
        }

        public void Approve(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int requestId)
            {
                var request = _reschedulingRequestService.GetById(requestId);
                _reschedulingRequestService.AcceptRequest(request);

                var vm = Requests.FirstOrDefault(r => r.ManageRequestId == request.Id);
                if (vm != null)
                    vm.Status = ReschedulingRequest.StatusType.Accepted; // update UI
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
                    var request = _reschedulingRequestService.GetById(requestId);

                    var vm = Requests.FirstOrDefault(r => r.ManageRequestId == request.Id);
                    if (vm != null)
                    {
                        vm.Comment = string.IsNullOrWhiteSpace(popup.Comment) ? null : popup.Comment;
                        vm.Status = ReschedulingRequest.StatusType.Declined;
                    }

                    _reschedulingRequestService.DeclineRequest(request, popup.LeaveComment ? popup.Comment : null);
                    
                    DataContext = null;
                    DataContext = this;
                }
            }
        }
    }
}
