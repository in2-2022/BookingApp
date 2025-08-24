using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class TourReviewForm : Page
{
    private readonly int _tourId;
    private readonly int _touristId;
    private readonly TourReviewService _reviewService;

    public TourReviewForm(int tourId, int touristId)
    {
        InitializeComponent();
        _tourId = tourId;
        _touristId = touristId;
        _reviewService = new TourReviewService();
    }

    private void SubmitReview_Click(object sender, RoutedEventArgs e)
    {
        int knowledge = (int)KnowledgeSlider.Value;
        int language = (int)LanguageSlider.Value;
        int interestingness = (int)InterestingnessSlider.Value;
        string comment = CommentBox.Text;

        try
        {
            _reviewService.SubmitReview(
                _tourId,
                tourRealizationId: _tourId, // ovde zavisi da li imaš TourRealization
                _touristId,
                knowledge,
                language,
                interestingness,
                comment,
                new List<string>() // za sad bez slika
            );

            MessageBox.Show("Review submitted successfully!");
            this.NavigationService.GoBack();
        }
        catch (System.Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message);
        }
    }
}