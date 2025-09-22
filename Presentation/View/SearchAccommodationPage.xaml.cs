using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Presentation.ViewModel;
using BookingApp.Services;


namespace BookingApp.Presentation.View
{
    public partial class SearchAccommodationPage : Page
    {

        public User LoggedInUser { get; set; }
        public SearchAccommodationViewModel VM => DataContext as SearchAccommodationViewModel;

        public SearchAccommodationPage(User guest)
        {
            InitializeComponent();
            LoggedInUser = guest;
            DataContext = new SearchAccommodationViewModel(LoggedInUser);
            VM.CityTextBox = CityBox;
            VM.CountryTextBox = CountryBox;
            VM.TypeComboBox = TypeBox;

        }
        public void StartDemoFromOverview()
        {
            VM.StartDemo();
        }

        public void StopDemoFromOverview()
        {
            VM.StopDemo();
        }
        
    }
}
