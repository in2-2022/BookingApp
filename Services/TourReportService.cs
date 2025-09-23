using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BookingApp.Model;
using BookingApp.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BookingApp.Services
{
    
    public class TourReportService
    {
        private readonly VisitorService _visitorService;
        private readonly TourTrackingService _tourTrackingService;
        private readonly TourService _tourService;

        public TourReportService()
        {
            _visitorService = new VisitorService();
            _tourTrackingService = new TourTrackingService();
            _tourService = new TourService();
        }

        public void GenerateTourReport(TourTracking selectedTour, string filePath = null)
        {
            if (selectedTour == null)
                throw new ArgumentNullException(nameof(selectedTour));

            // Get all visitors for this tour
            var visitors = GetVisitorsForTour(selectedTour);
            
            // Get the tour details
            var tour = _tourService.GetById(selectedTour.TourId);
            
            // Generate default file path if not provided
            if (string.IsNullOrEmpty(filePath))
            {
                var fileName = $"Tour_Report_{selectedTour.TourId}_{selectedTour.StartDateTime:yyyy-MM-dd_HH-mm}.pdf";
                filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);
            }

            // Generate the PDF
            Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    // Header
                    page.Header().Element(container => CreateHeader(container, selectedTour, tour));

                    // Content
                    page.Content().Column(content =>
                    {
                        content.Spacing(15);

                        // Tour Information Section
                        content.Item().Element(container => CreateTourInfoSection(container, selectedTour, tour, visitors));

                        // Age Statistics Section
                        content.Item().Element(container => CreateAgeStatisticsSection(container, visitors));

                        // Visitors List Section
                        content.Item().Element(container => CreateVisitorsSection(container, visitors));
                    });

                    // Footer
                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                        text.Span(" • Generated on ");
                        text.Span(DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                    });
                });
            }).GeneratePdf(filePath);
        }

        private List<Visitor> GetVisitorsForTour(TourTracking tour)
        {
            if (tour.StartVisitorsIds == null || tour.StartVisitorsIds.Count == 0)
                return new List<Visitor>();

            // Use the existing method from your VisitorService
            var visitors = _visitorService.GetAllByIds(tour.StartVisitorsIds);
            
            return visitors.OrderBy(v => v.Name).ToList();
        }

        private void CreateHeader(IContainer container, TourTracking tourTracking, Tour tour)
        {
            container.Background(Colors.Blue.Medium)
                     .Padding(20)
                     .Column(column =>
                     {
                         column.Spacing(5);
                         column.Item().Text($"🚌 {tour?.Name ?? "Tour Report"}")
                               .FontSize(24)
                               .Bold()
                               .FontColor(Colors.White);
                         
                         column.Item().Text($"Tour ID: {tourTracking.TourId} | {tour?.Location?.FullLocation ?? "Unknown Location"}")
                               .FontSize(14)
                               .FontColor(Colors.White);
                     });
        }

        private void CreateTourInfoSection(IContainer container, TourTracking tourTracking, Tour tour, List<Visitor> visitors)
        {
            container.Border(1)
                     .BorderColor(Colors.Grey.Lighten2)
                     .Padding(15)
                     .Column(column =>
                     {
                         column.Spacing(8);

                         // Section Title
                         column.Item()
                               .Text("📋 Tour Information")
                               .FontSize(18)
                               .Bold()
                               .FontColor(Colors.Blue.Darken2);

                         // Tour Details in a table-like format
                         column.Item().Row(row =>
                         {
                             row.RelativeItem().Column(leftCol =>
                             {
                                 leftCol.Item().Row(detailRow =>
                                 {
                                     detailRow.ConstantItem(140).Text("Tour Name:").SemiBold();
                                     detailRow.RelativeItem().Text(tour?.Name ?? "Unknown Tour");
                                 });
                                 
                                 leftCol.Item().Row(detailRow =>
                                 {
                                     detailRow.ConstantItem(140).Text("Tour ID:").SemiBold();
                                     detailRow.RelativeItem().Text(tourTracking.TourId.ToString());
                                 });
                                 
                                 leftCol.Item().Row(detailRow =>
                                 {
                                     detailRow.ConstantItem(140).Text("Location:").SemiBold();
                                     detailRow.RelativeItem().Text(tour?.Location?.FullLocation ?? "Unknown Location");
                                 });
                                 
                                 leftCol.Item().Row(detailRow =>
                                 {
                                     detailRow.ConstantItem(140).Text("Language:").SemiBold();
                                     detailRow.RelativeItem().Text(tour?.Language.ToString() ?? "Unknown");
                                 });
                                 
                                 leftCol.Item().Row(detailRow =>
                                 {
                                     detailRow.ConstantItem(140).Text("Duration:").SemiBold();
                                     detailRow.RelativeItem().Text(tour?.DurationInHours > 0 ? $"{tour.DurationInHours} hours" : "N/A");
                                 });
                             });

                             row.RelativeItem().Column(rightCol =>
                             {
                                 rightCol.Item().Row(detailRow =>
                                 {
                                     detailRow.ConstantItem(140).Text("Start Date:").SemiBold();
                                     detailRow.RelativeItem().Text(tourTracking.StartDateTime.ToString("dddd, MMMM dd, yyyy"));
                                 });
                                 
                                 rightCol.Item().Row(detailRow =>
                                 {
                                     detailRow.ConstantItem(140).Text("Start Time:").SemiBold();
                                     detailRow.RelativeItem().Text(tourTracking.StartDateTime.ToString("HH:mm"));
                                 });
                                 
                                 rightCol.Item().Row(detailRow =>
                                 {
                                     detailRow.ConstantItem(140).Text("Max Capacity:").SemiBold();
                                     detailRow.RelativeItem().Text(tourTracking.MaxVisitorCount.ToString());
                                 });
                                 
                                 rightCol.Item().Row(detailRow =>
                                 {
                                     detailRow.ConstantItem(140).Text("Actual Visitors:").SemiBold();
                                     detailRow.RelativeItem().Text(visitors.Count.ToString());
                                 });
                                 
                                 rightCol.Item().Row(detailRow =>
                                 {
                                     detailRow.ConstantItem(140).Text("Utilization:").SemiBold();
                                     var utilization = tourTracking.MaxVisitorCount > 0 ? 
                                         (double)visitors.Count / tourTracking.MaxVisitorCount * 100 : 0;
                                     detailRow.RelativeItem().Text($"{utilization:F1}%");
                                 });
                             });
                         });

                         // Tour Description (if available)
                         if (!string.IsNullOrEmpty(tour?.Description))
                         {
                             column.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten3);
                             
                             column.Item().Row(detailRow =>
                             {
                                 detailRow.ConstantItem(140).Text("Description:").SemiBold();
                                 detailRow.RelativeItem().Text(tour.Description).FontSize(10);
                             });
                         }

                         // Key Points (if available)
                         if (tour?.KeyPoints != null && tour.KeyPoints.Any())
                         {
                             column.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten3);
                             
                             column.Item().Row(detailRow =>
                             {
                                 detailRow.ConstantItem(140).Text("Key Points:").SemiBold();
                                 detailRow.RelativeItem().Text(string.Join(" • ", tour.KeyPoints)).FontSize(10);
                             });
                         }
                     });
        }

        private void CreateAgeStatisticsSection(IContainer container, List<Visitor> visitors)
        {
            var ageStats = CalculateAgeStatistics(visitors);

            container.Border(1)
                     .BorderColor(Colors.Grey.Lighten2)
                     .Padding(15)
                     .Column(column =>
                     {
                         column.Spacing(10);

                         // Section Title
                         column.Item()
                               .Text("📊 Age Group Statistics")
                               .FontSize(18)
                               .Bold()
                               .FontColor(Colors.Blue.Darken2);

                         // Age group cards
                         column.Item().Row(row =>
                         {
                             row.Spacing(10);
                             
                             // Under 18
                             row.RelativeItem().Border(2)
                                              .BorderColor(Colors.Blue.Medium)
                                              .Padding(10)
                                              .Column(col =>
                                              {
                                                  col.Item().AlignCenter().Text("Under 18")
                                                     .SemiBold()
                                                     .FontColor(Colors.Blue.Medium);
                                                  col.Item().AlignCenter().Text(ageStats.Under18.ToString())
                                                     .FontSize(24)
                                                     .Bold()
                                                     .FontColor(Colors.Blue.Medium);
                                              });

                             // 18-50
                             row.RelativeItem().Border(2)
                                              .BorderColor(Colors.Green.Medium)
                                              .Padding(10)
                                              .Column(col =>
                                              {
                                                  col.Item().AlignCenter().Text("18 - 50")
                                                     .SemiBold()
                                                     .FontColor(Colors.Green.Medium);
                                                  col.Item().AlignCenter().Text(ageStats.Adult18To50.ToString())
                                                     .FontSize(24)
                                                     .Bold()
                                                     .FontColor(Colors.Green.Medium);
                                              });

                             // Over 50
                             row.RelativeItem().Border(2)
                                              .BorderColor(Colors.Red.Medium)
                                              .Padding(10)
                                              .Column(col =>
                                              {
                                                  col.Item().AlignCenter().Text("Over 50")
                                                     .SemiBold()
                                                     .FontColor(Colors.Red.Medium);
                                                  col.Item().AlignCenter().Text(ageStats.Over50.ToString())
                                                     .FontSize(24)
                                                     .Bold()
                                                     .FontColor(Colors.Red.Medium);
                                              });
                         });
                     });
        }

        private void CreateVisitorsSection(IContainer container, List<Visitor> visitors)
        {
            container.Border(1)
                     .BorderColor(Colors.Grey.Lighten2)
                     .Padding(15)
                     .Column(column =>
                     {
                         column.Spacing(10);

                         // Section Title
                         column.Item()
                               .Text($"👥 Tour Participants ({visitors.Count} total)")
                               .FontSize(18)
                               .Bold()
                               .FontColor(Colors.Blue.Darken2);

                         if (visitors.Any())
                         {
                             // Table Header
                             column.Item().Background(Colors.Grey.Lighten4)
                                          .Padding(8)
                                          .Row(row =>
                                          {
                                              row.ConstantItem(40).Text("#").Bold();
                                              row.RelativeItem(2).Text("ID").Bold();
                                              row.RelativeItem(3).Text("First Name").Bold();
                                              row.RelativeItem(3).Text("Surname").Bold();
                                              row.RelativeItem(2).Text("Age").Bold();
                                              row.RelativeItem(2).Text("Age Group").Bold();
                                          });

                             // Visitor rows
                             for (int i = 0; i < visitors.Count; i++)
                             {
                                 var visitor = visitors[i];
                                 var backgroundColor = i % 2 == 0 ? Colors.White : Colors.Grey.Lighten5;
                                 
                                 column.Item().Background(backgroundColor)
                                              .Padding(8)
                                              .Row(row =>
                                              {
                                                  row.ConstantItem(40).Text((i + 1).ToString());
                                                  row.RelativeItem(2).Text(visitor.Id.ToString());
                                                  row.RelativeItem(3).Text(visitor.Name ?? "N/A");
                                                  row.RelativeItem(3).Text(visitor.Surname ?? "N/A");
                                                  row.RelativeItem(2).Text(visitor.Age.ToString());
                                                  row.RelativeItem(2).Text(GetAgeGroup(visitor.Age));
                                              });
                             }
                         }
                         else
                         {
                             column.Item().AlignCenter()
                                          .Padding(20)
                                          .Text("No visitors found for this tour")
                                          .Italic()
                                          .FontColor(Colors.Grey.Darken1);
                         }
                     });
        }

        private (int Under18, int Adult18To50, int Over50) CalculateAgeStatistics(List<Visitor> visitors)
        {
            int under18 = 0;
            int adult18To50 = 0;
            int over50 = 0;

            foreach (var visitor in visitors)
            {
                if (visitor.Age < 18)
                    under18++;
                else if (visitor.Age <= 50)
                    adult18To50++;
                else
                    over50++;
            }

            return (under18, adult18To50, over50);
        }

        private string GetAgeGroup(int age)
        {
            if (age < 18) return "Under 18";
            if (age <= 50) return "18-50";
            return "Over 50";
        }
    }
}