using System;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class CreateTourRequestPage : Page
{
    private readonly CreateTourRequestPageViewModel _viewModel;
    private readonly User _currentUser;
    
    
    public CreateTourRequestPage(User  currentUser)
    {
        InitializeComponent();

        _currentUser = currentUser;
        
        // Enter zatvara tastaturu
        VirtualKeyboard.EnterPressed += (s, e) => { HideKeyboard(); };
        
        
        // Registracija TextBox-ova
        RegisterTextBox(CityTextBox);
        RegisterTextBox(CountryTextBox);
        RegisterTextBox(LanguageTextBox);
        RegisterTextBox(PeopleTextBox);
        RegisterTextBox(DescriptionTextBox);
        
        _viewModel = new CreateTourRequestPageViewModel(_currentUser.Id);

        // Povezivanje dugmeta nazad
        _viewModel.GoBackAction = () =>
        {
            if (this.NavigationService?.CanGoBack == true)
                this.NavigationService.GoBack();
        };

        // Navigacija na MyRequestsPage nakon kreiranja requesta
        _viewModel.NavigateToMyRequestsPageAction = () =>
        {
            var page = new MyRequestsPage(_currentUser);
            this.NavigationService?.Navigate(page);
        };

        DataContext = _viewModel;
    }
    
    private void RegisterTextBox(TextBox tb)
    {
        tb.GotFocus += (s, e) => { ShowKeyboard(tb); };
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