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

            // Column chart: Requests by Language
            LanguageChartModel = new PlotModel { Title = "Requests by Language" };
            LanguageChartModel.Axes.Add(new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                Key = "LanguageAxis",
                Labels = { "English", "French", "Spanish", "German" }
            });
            LanguageChartModel.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Minimum = 0 });
            var langSeries = new ColumnSeries<>();
            langSeries.Items.Add(new ColumnItem(15));
            langSeries.Items.Add(new ColumnItem(8));
            langSeries.Items.Add(new ColumnItem(12));
            langSeries.Items.Add(new ColumnItem(5));
            LanguageChartModel.Series.Add(langSeries);

            // Column chart: Requests by Location
            LocationChartModel = new PlotModel { Title = "Requests by Location" };
            LocationChartModel.Axes.Add(new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                Key = "LocationAxis",
                Labels = { "Paris", "Rome", "Barcelona", "Berlin" }
            });
            LocationChartModel.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Minimum = 0 });
            /*var locSeries = new ColumnSeries();
            locSeries.Items.Add(new ColumnItem(10));
            locSeries.Items.Add(new ColumnItem(12));
            locSeries.Items.Add(new ColumnItem(9));
            locSeries.Items.Add(new ColumnItem(7));
            LocationChartModel.Series.Add(locSeries);*/

            // Column chart: Average People per Language
            AvgPeopleChartModel = new PlotModel { Title = "Average People per Language" };
            AvgPeopleChartModel.Axes.Add(new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                Key = "AvgPeopleAxis",
                Labels = { "English", "French", "Spanish", "German" }
            });
            AvgPeopleChartModel.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Minimum = 0 });
            /*var avgSeries = new ColumnSeries();
            avgSeries.Items.Add(new ColumnItem(3.5));
            avgSeries.Items.Add(new ColumnItem(2.8));
            avgSeries.Items.Add(new ColumnItem(4.0));
            avgSeries.Items.Add(new ColumnItem(2.5));
            AvgPeopleChartModel.Series.Add(avgSeries);*/
        }
    }
}
