using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Services;
using BookingApp.Services.Dtos;
using Microsoft.Win32;

namespace BookingApp.Presentation.View;

public partial class TourReviewForm : Page
{
   private readonly int _tourId;
        private readonly int _touristId;
        private readonly TourReviewService _reviewService;

        public TourReviewForm(int tourId, int touristId)
        {
            InitializeComponent();
            
            // Registruj sve TextBox-ove koji koriste tastaturu
            RegisterTextBox(CommentBox);
            
            VirtualKeyboard.EnterPressed += (s, e) =>
            {
                HideKeyboard();
            };
            
            _tourId = tourId;
            _touristId = touristId;
            _reviewService = new TourReviewService();
        }

        private void AddImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
                Multiselect = true
            };

            if (openFileDialog.ShowDialog() == true)
            {
                foreach (var filename in openFileDialog.FileNames)
                {
                    ImagesList.Items.Add(filename);
                }
            }
        }

        private void SubmitReview_Click(object sender, RoutedEventArgs e)
        {
            int knowledge = GetSelectedRating("KnowledgeRating");
            int language = GetSelectedRating("LanguageRating");
            int interestingness = GetSelectedRating("InterestingnessRating");
            string comment = CommentBox.Text;
            List<string> images = ImagesList.Items.Cast<string>().ToList();

            try
            {
                // Kreiramo DTO sa svim podacima
                var reviewDto = new TourReviewDto
                {
                    TourId = _tourId,
                    //TourRealizationId = _tourRealizationId, 
                    TouristId = _touristId,
                    KnowledgeRating = knowledge,
                    LanguageRating = language,
                    InterestingnessRating = interestingness,
                    Comment = comment,
                    Images = images
                };

                // Poziv metode sa DTO
                _reviewService.SubmitReview(reviewDto);

                MessageBox.Show("Review submitted successfully!");
                this.NavigationService.GoBack();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Error: You have already submitted a review for this tour!");
                this.NavigationService.GoBack();
            }
        }

        private int GetSelectedRating(string groupName)
        {
            foreach (RadioButton rb in FindVisualChildren<RadioButton>(this))
            {
                if (rb.GroupName == groupName && rb.IsChecked == true)
                {
                    return int.Parse(rb.Tag.ToString());
                }
            }
            return 0; // ili baciti grešku ako nije selektovano
        }

        private static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = System.Windows.Media.VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T t)
                    {
                        yield return t;
                    }

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }
        
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService?.CanGoBack == true)
                this.NavigationService.GoBack();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService?.CanGoBack == true)
                this.NavigationService.GoBack();
        }
        
        private void RegisterTextBox(TextBox tb)
        {
            tb.GotFocus += (s, e) =>
            {
                ShowKeyboard(tb);
            };
        }
        
        private void ShowKeyboard(TextBox tb)
        {
            VirtualKeyboard.TargetTextBox = tb;
            VirtualKeyboard.Visibility = Visibility.Visible;
        }

        private void HideKeyboard()
        {
            VirtualKeyboard.Visibility = Visibility.Collapsed;
        }

}