using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class CreateTourRequestPage : Page
{
    private readonly TourRequestService _service;
        private readonly int _touristId;
        
        private TourRequest _request; // za slučaj složenih delova
        
       


        public CreateTourRequestPage(int touristId)
        {
            InitializeComponent();
            _service = new TourRequestService();
            _touristId = touristId;
            _request = new TourRequest { TouristId = touristId }; // nova instanca
            
            
            
         


        }
        
        // Novi konstruktor za složene ture
        public CreateTourRequestPage(int touristId, TourRequest request)
        {
            InitializeComponent();
            _service = new TourRequestService();
            _touristId = touristId;
            _request = request ?? new TourRequest { TouristId = touristId };

            // Popuni polja UI-ja sa postojećim vrednostima ako postoje
            if (!string.IsNullOrEmpty(_request.City)) CityTextBox.Text = _request.City;
            if (!string.IsNullOrEmpty(_request.Country)) CountryTextBox.Text = _request.Country;
            if (!string.IsNullOrEmpty(_request.Description)) DescriptionTextBox.Text = _request.Description;
            if (!string.IsNullOrEmpty(_request.Language)) LanguageTextBox.Text = _request.Language;
            if (_request.PeopleCount > 0) PeopleCountTextBox.Text = _request.PeopleCount.ToString();
            if (!string.IsNullOrEmpty(_request.PeopleInfo)) PeopleInfoTextBox.Text = _request.PeopleInfo;
            if (_request.StartDate != DateTime.MinValue) StartDatePicker.SelectedDate = _request.StartDate;
            if (_request.EndDate != DateTime.MinValue) EndDatePicker.SelectedDate = _request.EndDate;
        }

        private void CreateRequest_Click(object sender, RoutedEventArgs e)
{
    // Validacija (ista kao i ranije)
    if (string.IsNullOrWhiteSpace(CityTextBox.Text) ||
        string.IsNullOrWhiteSpace(CountryTextBox.Text) ||
        string.IsNullOrWhiteSpace(DescriptionTextBox.Text) ||
        string.IsNullOrWhiteSpace(LanguageTextBox.Text) ||
        string.IsNullOrWhiteSpace(PeopleCountTextBox.Text) ||
        string.IsNullOrWhiteSpace(PeopleInfoTextBox.Text) ||
        !StartDatePicker.SelectedDate.HasValue ||
        !EndDatePicker.SelectedDate.HasValue)
    {
        MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        return;
    }

    if (!int.TryParse(PeopleCountTextBox.Text, out int peopleCount) || peopleCount <= 0)
    {
        MessageBox.Show("Number of people must be a positive integer.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        return;
    }

    DateTime startDate = StartDatePicker.SelectedDate.Value;
    DateTime endDate = EndDatePicker.SelectedDate.Value;

    if (endDate < startDate)
    {
        MessageBox.Show("End date must be after start date.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        return;
    }

    // Popunjavanje _request
    _request.City = CityTextBox.Text.Trim();
    _request.Country = CountryTextBox.Text.Trim();
    _request.Description = DescriptionTextBox.Text.Trim();
    _request.Language = LanguageTextBox.Text.Trim();
    _request.PeopleCount = peopleCount;
    _request.PeopleInfo = PeopleInfoTextBox.Text.Trim();
    _request.StartDate = startDate;
    _request.EndDate = endDate;
    _request.Status = TourRequestStatus.OnHold;
    

    

    try
    {
        // Ako je ovo složeni deo, _request već postoji, samo sačuvaj
        if (_request.Id == 0)
            _service.Create(_request); // novi zahtev
        else
            _service.Update(_request); // update postojeći

        MessageBox.Show("Tour request saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

        // Vraćanje na stranicu složenih delova ili MyRequestsPage
        NavigationService?.GoBack();
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Error saving tour request: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}

    
}