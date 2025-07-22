using System.Windows.Controls;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using BookingApp.Domain.Model;
using BookingApp.Model;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;

namespace BookingApp.Presentation.View;

public partial class OwnerRatingForm:Page
{
    private OwnerRatingService  _ownerRatingService;
    private User LoggedInUser;
    private int ReservationId;
    private AccommodationService _accommodationService;
    private ReservationService _reservationService;
    
    private List<Button> cleanlinessStars = new();
    private List<Button> ruleStars = new();
    private int cleanlinessRating = 0;
    private int correctnessRating = 0;
    
    
    public OwnerRatingForm(int reservationId, User guest, OwnerRatingService ownerRatingService, AccommodationService accommodationService, ReservationService reservationService)
    {
        InitializeComponent();
        LoggedInUser = guest;
        _ownerRatingService = ownerRatingService;
        ReservationId = reservationId;
        _accommodationService = accommodationService;
        _reservationService = reservationService;
        
        GenerateStars(CleanlinessInput, cleanlinessStars, Cleanliness_Hover, Cleanliness_Leave, Cleanliness_Click);
        GenerateStars(CorrectnessInput, ruleStars, Correctness_Hover, Correctness_Leave, Correctness_Click);
    }
    
    private void GenerateStars(StackPanel panel, List<Button> list, MouseEventHandler hover, MouseEventHandler leave, RoutedEventHandler click)
    {
        for (int i = 1; i <= 5; i++)
        {
            var star = new Button
            {
                Content = "★",
                FontSize = 24,
                Tag = i,
                Foreground = Brushes.Gray,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };

            star.MouseEnter += hover;
            star.MouseLeave += leave;
            star.Click += click;

            list.Add(star);
            panel.Children.Add(star);
        }
    }
    
    private void HighlightStars(List<Button> stars, int value)
    {
        for (int i = 0; i < stars.Count; i++)
        {
            stars[i].Foreground = i < value ? Brushes.Gold : Brushes.Gray;
        }
    }

    // Čistoća
    private void Cleanliness_Hover(object sender, MouseEventArgs e)
    {
        int val = int.Parse((sender as Button).Tag.ToString());
        HighlightStars(cleanlinessStars, val);
    }

    private void Cleanliness_Leave(object sender, MouseEventArgs e)
    {
        HighlightStars(cleanlinessStars, cleanlinessRating);
    }

    private void Cleanliness_Click(object sender, RoutedEventArgs e)
    {
        cleanlinessRating = int.Parse((sender as Button).Tag.ToString());
        HighlightStars(cleanlinessStars, cleanlinessRating);
    }

    // Pravila
    private void Correctness_Hover(object sender, MouseEventArgs e)
    {
        int val = int.Parse((sender as Button).Tag.ToString());
        HighlightStars(ruleStars, val);
    }

    private void Correctness_Leave(object sender, MouseEventArgs e)
    {
        HighlightStars(ruleStars, correctnessRating);
    }

    private void Correctness_Click(object sender, RoutedEventArgs e)
    {
        correctnessRating = int.Parse((sender as Button).Tag.ToString());
        HighlightStars(ruleStars, correctnessRating);
    }

    public void ConfirmOwnerRatingClick(object sender, RoutedEventArgs e)
    {
        string comment = CommentInput.Text;
      
      List<string> imagePaths = ImagePathsList.Items
          .Cast<string>()
          .ToList();
        
        var reservation = _reservationService.GetReservationById(ReservationId);
        if (reservation == null)
        {
            MessageBox.Show("Reservation not found.");
            return;
        }

        var accommodation = _accommodationService.GetById(reservation.AccommodationId);
        
        var rating = new OwnerRating
        {
            Id = _ownerRatingService.GetNextId(),
            GuestId = LoggedInUser.Id,
            OwnerId = accommodation.OwnerId,
            AccommodationId = reservation.AccommodationId,
            ReservationId = reservation.Id,
            Cleanliness = cleanlinessRating,
            OwnerCorectness = correctnessRating,
            Comment = comment,
            ImagePaths = imagePaths,
            RatedAt = DateTime.Now
        };

        _ownerRatingService.SubmitRating(rating);

        var result = MessageBox.Show(
            "Your rating is confirmed.\nClick OK to be redirected to the Home page.",
            "Rating Submitted",
            MessageBoxButton.OK,
            MessageBoxImage.Information
        );

        if (result == MessageBoxResult.OK)
        {
            NavigationService?.Navigate(new GuestHomePage()); 
        }
    }
    
    private void AddImagePathClick(object sender, RoutedEventArgs e)
    {
       var dialog = new OpenFileDialog
       {
           Title = "Select an Image",
           Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png",
           Multiselect = false,
           InitialDirectory = System.IO.Path.GetFullPath("../../../Resources/Images") // adjust path if needed
       };

       bool? result = dialog.ShowDialog();
       if (result == true)
       {
           string selectedPath = dialog.FileName;
           // Resolve project root
           string projectRoot = System.IO.Path.GetFullPath("../");

           // Make relative path
           Uri fullPathUri = new Uri(selectedPath);
           Uri relativeUri = new Uri(projectRoot);
           string relativePath = relativeUri.MakeRelativeUri(fullPathUri).ToString();

           relativePath = relativePath.Replace('\\', '/');

           ImagePathsList.Items.Add(relativePath);
       }

    }


}
    