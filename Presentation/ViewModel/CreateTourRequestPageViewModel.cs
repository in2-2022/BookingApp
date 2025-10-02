using System;
using System.Windows;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.Services;

namespace BookingApp.Presentation.ViewModel;

public class CreateTourRequestPageViewModel : BaseViewModel
    {
        private readonly TourRequestService _service;
        private readonly int _touristId;

        // Polja za binding
        public string City { get; set; }
        public string Country { get; set; }
        public string Description { get; set; }
        public string Language { get; set; }
        public string PeopleInfo { get; set; }
        public string PeopleCount { get; set; }   // čuvamo kao string zbog TextBox-a
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Komande
        public ICommand CreateRequestCommand { get; }
        
        public ICommand GoBackCommand { get; }      // komanda za dugme ←
        
        public Action? GoBackAction { get; set; }  // delegat za navigaciju nazad

        public Action? NavigateToMyRequestsPageAction { get; set; }
        public CreateTourRequestPageViewModel(int touristId)
        {
            _touristId = touristId;
            _service = new TourRequestService();

            CreateRequestCommand = new RelayCommand(CreateRequest);
            GoBackCommand = new RelayCommand(_ => GoBackAction?.Invoke());
        }

        private void CreateRequest(object? _)
        {
            // 1️⃣ Validacija
            if (string.IsNullOrWhiteSpace(City) ||
                string.IsNullOrWhiteSpace(Country) ||
                string.IsNullOrWhiteSpace(Description) ||
                string.IsNullOrWhiteSpace(Language) ||
                string.IsNullOrWhiteSpace(PeopleCount) ||
                //string.IsNullOrWhiteSpace(PeopleInfo) ||
                !StartDate.HasValue ||
                !EndDate.HasValue)
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(PeopleCount, out int peopleCount) || peopleCount <= 0)
            {
                MessageBox.Show("Number of people must be a positive integer.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (EndDate.Value < StartDate.Value)
            {
                MessageBox.Show("End date must be after start date.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2️⃣ Kreiranje request-a
            var newRequest = new TourRequest
            {
                TouristId = _touristId,
                City = City.Trim(),
                Country = Country.Trim(),
                Description = Description.Trim(),
                Language = Language.Trim(),
                PeopleCount = peopleCount,
                //PeopleInfo = PeopleInfo.Trim(),
                StartDate = StartDate.Value,
                EndDate = EndDate.Value,
                Status = TourRequestStatus.OnHold
                
                
            };
            
            MessageBox.Show("Tour request created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            
            // Navigacija
            //NavigateToMyRequestsPageAction?.Invoke();

            /*try
            {
                _service.Create(newRequest);

                MessageBox.Show("Tour request created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                // Navigacija – sad može preko NavigationService-a
                var nav = System.Windows.Navigation.NavigationService.GetNavigationService(
                    System.Windows.Application.Current.MainWindow.Content as System.Windows.DependencyObject
                );
                nav?.Navigate(new BookingApp.Presentation.View.MyRequestsPage(_touristId));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating tour request: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }*/
        }
    }

