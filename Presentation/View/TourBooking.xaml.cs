using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;
using BookingApp.Repository;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class TourBooking : Page
{
    
    public TourBookingViewModel ViewModel { get; }
    public TourBooking(Tour selectedTour)
    {
        InitializeComponent();
        
        VirtualKeyboard.EnterPressed += (s, e) =>
        {
            HideKeyboard();
        };

        
        // Registruj sve TextBox-ove koji koriste tastaturu
        RegisterTextBox(PeopleTextBox);
        
       
        // Prosledi parametar u ViewModel
        ViewModel = new TourBookingViewModel(selectedTour);

        
        // Back dugme
        ViewModel.GoBackAction = () =>
        {
            if (this.NavigationService != null && this.NavigationService.CanGoBack)
                this.NavigationService.GoBack();
        };

        DataContext = ViewModel;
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
    
    private void ParticipantTextBox_Loaded(object sender, RoutedEventArgs e)
    {
        if (sender is TextBox tb)
        {
            RegisterTextBox(tb);
        }
    }
    
    

}