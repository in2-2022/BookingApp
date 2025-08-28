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

        public SearchAccommodationPage(User guest)
        {
            InitializeComponent();
            LoggedInUser = guest;
            DataContext = new SearchAccommodationViewModel(LoggedInUser);
        }
        
    }
}
