/*using BookingApp.Services;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace BookingApp.Presentation.View
{
    public partial class ReportWindow : Window
    {
        private readonly OwnerReportService _reportService;
        private readonly int _ownerId = 1; // zameni sa pravim ownerId

        public ReportWindow(OwnerReportService reportService)
        {
            InitializeComponent();
            _reportService = reportService;

            // Popuni ItemsControl
            ReportList.ItemsSource = _reportService.GenerateReport(_ownerId);
        }

        private void GeneratePdf_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var pdfBytes = _reportService.GeneratePdfReport(_ownerId);
                string filePath = Path.Combine(Path.GetTempPath(), "OwnerReport.pdf");

                File.WriteAllBytes(filePath, pdfBytes);

                // Otvori PDF automatski
                Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error generating PDF: {ex.Message}");
            }
        }
    }
}*/