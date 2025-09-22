using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;

namespace BookingApp.Presentation.ViewModel
{
    public class TourStatisticsPageViewModel
    {
        public PlotModel PieChartModel { get; set; }
        public PlotModel LanguageChartModel { get; set; }
        public PlotModel LocationChartModel { get; set; }
        public PlotModel AvgPeopleChartModel { get; set; }

        public TourStatisticsPageViewModel()
        {
            // Pie chart: Accepted vs Rejected
            PieChartModel = new PlotModel { Title = "Accepted vs Rejected" };
            var pieSeries = new PieSeries
            {
                StrokeThickness = 0.25,
                InsideLabelPosition = 0.5,
                AngleSpan = 360,
                StartAngle = 0
            };
            pieSeries.Slices.Add(new PieSlice("Accepted", 70) { IsExploded = false });
            pieSeries.Slices.Add(new PieSlice("Rejected", 30) { IsExploded = false });
            PieChartModel.Series.Add(pieSeries);

            // Line chart: Requests by Language
            LanguageChartModel = new PlotModel { Title = "Requests by Language" };
            var languageAxis = new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                Key = "LanguageAxis",
                Labels = { "English", "French", "Spanish", "German" }
            };
            LanguageChartModel.Axes.Add(languageAxis);
            LanguageChartModel.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Minimum = 0 });

            var languageSeries = new LineSeries { Title = "Requests" };
            languageSeries.Points.Add(new DataPoint(0, 15)); // English
            languageSeries.Points.Add(new DataPoint(1, 8));  // French
            languageSeries.Points.Add(new DataPoint(2, 12)); // Spanish
            languageSeries.Points.Add(new DataPoint(3, 5));  // German
            LanguageChartModel.Series.Add(languageSeries);

            // Line chart: Requests by Location
            LocationChartModel = new PlotModel { Title = "Requests by Location" };
            var locationAxis = new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                Key = "LocationAxis",
                Labels = { "Paris", "Rome", "Barcelona", "Berlin" }
            };
            LocationChartModel.Axes.Add(locationAxis);
            LocationChartModel.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Minimum = 0 });

            var locationSeries = new LineSeries { Title = "Requests" };
            locationSeries.Points.Add(new DataPoint(0, 10)); // Paris
            locationSeries.Points.Add(new DataPoint(1, 12)); // Rome
            locationSeries.Points.Add(new DataPoint(2, 9));  // Barcelona
            locationSeries.Points.Add(new DataPoint(3, 7));  // Berlin
            LocationChartModel.Series.Add(locationSeries);

            // Column chart: Average People per Language (ostavimo kao Pie ili Line po želji)
            AvgPeopleChartModel = new PlotModel { Title = "Average People per Language" };
            AvgPeopleChartModel.Axes.Add(new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                Key = "AvgPeopleAxis",
                Labels = { "English", "French", "Spanish", "German" }
            });
            AvgPeopleChartModel.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Minimum = 0 });
            var avgSeries = new LineSeries { Title = "Average People" };
            avgSeries.Points.Add(new DataPoint(0, 3.5));
            avgSeries.Points.Add(new DataPoint(1, 2.8));
            avgSeries.Points.Add(new DataPoint(2, 4.0));
            avgSeries.Points.Add(new DataPoint(3, 2.5));
            AvgPeopleChartModel.Series.Add(avgSeries);
        }
    }
}