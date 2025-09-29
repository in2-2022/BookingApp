using BookingApp.Domain.Model;
using BookingApp.Services.Dtos;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BookingApp.Domain.RepositoryInterfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BookingApp.Services
{
    public class OwnerReportService
    {
        private readonly IOwnerRatingRepository _ownerRatingRepository;
        private readonly IAccommodationRepository _accommodationRepository;

        public OwnerReportService(IOwnerRatingRepository ownerRatingRepository, IAccommodationRepository accommodationRepository)
        {
            _ownerRatingRepository = ownerRatingRepository;
            _accommodationRepository = accommodationRepository;

            // Licenca za QuestPDF Community
            QuestPDF.Settings.License = LicenseType.Community;
        }

        // Generiši DTO listu
        public List<AccommodationReportDto> GenerateReport(int ownerId)
        {
            var ratings = _ownerRatingRepository.GetByOwnerId(ownerId);

            return ratings
                .GroupBy(r => r.AccommodationId)
                .Select(g =>
                {
                    var accommodation = _accommodationRepository.GetById(g.Key);
                    return new AccommodationReportDto
                    {
                        AccommodationName = accommodation?.Name ?? "Unknown",
                        AvgCleanliness = g.Any() ? g.Average(r => r.Cleanliness) : 0,
                        AvgOwnerCorrectness = g.Any() ? g.Average(r => r.OwnerCorectness) : 0
                    };
                })
                .ToList();
        }

        // Generiši PDF iz DTO
        public byte[] GeneratePdfReport(List<AccommodationReportDto> reportData)
        {
            using var stream = new MemoryStream();

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);

                    // Naslov sa razmakom
                    page.Header()
                        .Text("Owner Ratings Report")
                        .FontSize(22)
                        .SemiBold();

                    // Tabela
                    page.Content()
                        .Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2); // Accommodation
                                columns.RelativeColumn(1); // Cleanliness
                                columns.RelativeColumn(1); // Owner Correctness
                            });

                            // Header tabele
                            table.Header(header =>
                            {
                                header.Cell().Text("Accommodation").Bold();
                                header.Cell().Text("Avg Cleanliness").Bold();
                                header.Cell().Text("Avg Owner Correctness").Bold();
                            });

                            // Redovi
                            foreach (var item in reportData)
                            {
                                table.Cell().Text(item.AccommodationName);
                                table.Cell().Text(item.AvgCleanliness.ToString("0.00"));
                                table.Cell().Text(item.AvgOwnerCorrectness.ToString("0.00"));
                            }

                            
                        });

                    // Footer sa brojem stranica
                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.CurrentPageNumber();
                            x.Span(" / ");
                            x.TotalPages();
                        });
                });
            }).GeneratePdf(stream);

            return stream.ToArray();
        }
    }
}

namespace BookingApp.Services.Dtos
{
    public class AccommodationReportDto
    {
        public string AccommodationName { get; set; }
        public double AvgCleanliness { get; set; }
        public double AvgOwnerCorrectness { get; set; }
    }
}
