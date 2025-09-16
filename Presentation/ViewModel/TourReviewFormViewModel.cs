using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Forms.VisualStyles;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Services;
using BookingApp.ViewModels;
using System.Windows;

namespace BookingApp.Presentation.ViewModel
{
    public class TourReviewFormViewModel : ViewModelBase
    {
        private readonly int _tourId;
        private readonly int _touristId;
        private readonly TourReviewService _reviewService;

        public TourReviewFormViewModel(int tourId, int touristId)
        {
            _tourId = tourId;
            _touristId = touristId;
            _reviewService = new TourReviewService();

            Images = new ObservableCollection<string>();

            SubmitReviewCommand = new RelayCommand(_ => SubmitReview());
            AddImageCommand = new RelayCommand(_ => AddImage());
        }

        // Rating properties
        private int _knowledgeRating;
        public int KnowledgeRating
        {
            get => _knowledgeRating;
            set => SetProperty(ref _knowledgeRating, value);
        }

        private int _languageRating;
        public int LanguageRating
        {
            get => _languageRating;
            set => SetProperty(ref _languageRating, value);
        }

        private int _interestingnessRating;
        public int InterestingnessRating
        {
            get => _interestingnessRating;
            set => SetProperty(ref _interestingnessRating, value);
        }

        // Comment
        private string _comment;
        public string Comment
        {
            get => _comment;
            set => SetProperty(ref _comment, value);
        }

        // Images
        public ObservableCollection<string> Images { get; }

        // Commands
        public ICommand SubmitReviewCommand { get; }
        public ICommand AddImageCommand { get; }

        // Event za navigaciju
        public event Action RequestClose;

        private void AddImage()
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
                Multiselect = true
            };

            bool? result = openFileDialog.ShowDialog();
            if (result == true)
            {
                foreach (var filename in openFileDialog.FileNames)
                {
                    Images.Add(filename);
                }
            }
        }

        private void SubmitReview()
        {
            try
            {
                var reviewDto = new TourReviewDto
                {
                    TourId = _tourId,
                    TouristId = _touristId,
                    KnowledgeRating = KnowledgeRating,
                    LanguageRating = LanguageRating,
                    InterestingnessRating = InterestingnessRating,
                    Comment = Comment,
                    Images = new System.Collections.Generic.List<string>(Images)
                };

                _reviewService.SubmitReview(reviewDto);

                MessageBox.Show("Review submitted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                RequestClose?.Invoke(); // signal View-u da se vrati nazad
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show("Error: You have already submitted a review for this tour!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                RequestClose?.Invoke();
            }
        }
    }
}
