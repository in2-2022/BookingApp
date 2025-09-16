using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;
using BookingApp.Repository;
using BookingApp.Services;


namespace BookingApp.Presentation.View
{
    public partial class SearchTourPage : Page
    {
        public SearchTourPage(User loggedInUser)
        {
            InitializeComponent();
            DataContext = new SearchTourPageViewModel(loggedInUser);
        }
    }
  
 
    
}