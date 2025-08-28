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
using BookingApp.Presentation.ViewModel;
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
    
    private readonly OwnerRatingFormViewModel ownerRatingFormViewModel;
    
    
    public OwnerRatingForm(int reservationId, User guest, OwnerRatingService ownerRatingService, AccommodationService accommodationService, ReservationService reservationService)
    {
        InitializeComponent();
        LoggedInUser = guest;
        _ownerRatingService = ownerRatingService;
        ReservationId = reservationId;
        _accommodationService = accommodationService;
        _reservationService = reservationService;
        
        ownerRatingFormViewModel = new OwnerRatingFormViewModel(reservationId, guest,
            ownerRatingService, accommodationService, reservationService);

        ownerRatingFormViewModel.OnRequestNavigation += NavigateToPage;

        DataContext = ownerRatingFormViewModel;
        
        //GenerateStars(CleanlinessInput, ownerRatingFormViewModel, isCleanliness:true);
        //GenerateStars(CorrectnessInput, ownerRatingFormViewModel, isCleanliness:false);
        
        GenerateStars(CleanlinessInput, cleanlinessStars, true);
        GenerateStars(CorrectnessInput, ruleStars, false);
        
        //GenerateStars(CleanlinessInput, cleanlinessStars, Cleanliness_Hover, Cleanliness_Leave, Cleanliness_Click);
        //GenerateStars(CorrectnessInput, ruleStars, Correctness_Hover, Correctness_Leave, Correctness_Click);
    }
    
    private void NavigateToPage(Page page) =>
        NavigationService?.Navigate(page);
    
    private void GenerateStars(StackPanel panel, List<Button> starsList, bool isCleanliness)
    {
        for (int i = 1; i <= 5; i++)
        {
            var star = CreateStarButton(i, isCleanliness, starsList);
            starsList.Add(star);
            panel.Children.Add(star);
        }
    }
    private Button CreateStarButton(int value, bool isCleanliness, List<Button> starsList)
    {
        var star = new Button
        {
            Content = "★",
            FontSize = 24,
            Tag = value,
            Foreground = Brushes.Gray,
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Cursor = Cursors.Hand
        };

        star.MouseEnter += (s, e) => HighlightStars(starsList, value);
        star.MouseLeave += (s, e) =>
            HighlightStars(starsList, isCleanliness ? ownerRatingFormViewModel.CleanlinessRating : ownerRatingFormViewModel.CorrectnessRating);

        star.Click += (s, e) =>
        {
            if (isCleanliness)
                ownerRatingFormViewModel.CleanlinessRating = value;
            else
                ownerRatingFormViewModel.CorrectnessRating = value;

            HighlightStars(starsList, value);
        };

        return star;
    }
    
    private void HighlightStars(List<Button> stars, int value)
    {
        for (int i = 0; i < stars.Count; i++)
        {
            stars[i].Foreground = i < value ? Brushes.Gold : Brushes.Gray;
        }
    }

}
    