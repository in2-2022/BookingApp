using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Presentation.ViewModel;
using BookingApp.Services;
using BookingApp.Services.Dtos;
using Microsoft.Win32;

namespace BookingApp.Presentation.View
{
    public partial class TourStatisticsPage : Page
    {
        private readonly TourStatisticsPageViewModel _viewModel;

        public TourStatisticsPage()
        {
            InitializeComponent();

            // Inicijalizacija ViewModel-a
            _viewModel = new TourStatisticsPageViewModel();
            DataContext = _viewModel;
        }
        
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService?.CanGoBack == true)
                this.NavigationService.GoBack();
        }
        
        
    }
    
    

}