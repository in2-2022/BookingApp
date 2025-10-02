using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Services;

namespace BookingApp.Presentation.View
{
    public partial class RequestStatisticsPage : Page
    {
        private readonly TourRequestService _tourRequestService;
        private readonly int _touristId;

        public RequestStatisticsPage(int touristId)
        {
            InitializeComponent();
            _touristId = touristId;
            _tourRequestService = new TourRequestService();

            LoadStatistics();
        }

        private void LoadStatistics()
        {
            var statistics = _tourRequestService.GetStatistics(_touristId);

            AcceptedText.Text = $"Accepted Requests: {statistics.AcceptedPercentage:F2}%";
            RejectedText.Text = $"Rejected Requests: {statistics.RejectedPercentage:F2}%";
            AveragePeopleText.Text = $"Average People per Accepted Request: {statistics.AveragePeoplePerAccepted:F2}";

            LanguageStats.ItemsSource = statistics.RequestsByLanguage
                .Select(l => $"{l.Key}: {l.Value} requests")
                .ToList();

            LocationStats.ItemsSource = statistics.RequestsByLocation
                .Select(l => $"{l.Key}: {l.Value} requests")
                .ToList();
        }
    }
}