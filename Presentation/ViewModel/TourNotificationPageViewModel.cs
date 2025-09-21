using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel
{
    public class TourNotificationViewModel : ViewModelBase
    {
        private ObservableCollection<TourNotificationDto> _notifications;
        public ObservableCollection<TourNotificationDto> Notifications
        {
            get => _notifications;
            set => SetProperty(ref _notifications, value);
        }

        // Komanda za back dugme
        public ICommand BackCommand { get; }

        // Akcija delegata za navigaciju (postavlja se iz Page-a)
        public Action? NavigateBackAction { get; set; }

        public TourNotificationViewModel()
        {
            // Dummy podaci
            Notifications = new ObservableCollection<TourNotificationDto>
            {
                new TourNotificationDto
                {
                    Name = "Belgrade City Tour",
                    City = "Belgrade",
                    Country = "Serbia",
                    Duration = "4 hours",
                    MaxPeople = 20,
                    Language = "English"
                },
                new TourNotificationDto
                {
                    Name = "Wine Tasting Experience",
                    City = "Novi Sad",
                    Country = "Serbia",
                    Duration = "3 hours",
                    MaxPeople = 15,
                    Language = "French"
                },
                new TourNotificationDto
                {
                    Name = "Historic Novi Sad Walk",
                    City = "Novi Sad",
                    Country = "Serbia",
                    Duration = "2 hours",
                    MaxPeople = 12,
                    Language = "English"
                },
                new TourNotificationDto
                {
                    Name = "Danube River Cruise",
                    City = "Belgrade",
                    Country = "Serbia",
                    Duration = "5 hours",
                    MaxPeople = 25,
                    Language = "German"
                },
                new TourNotificationDto
                {
                    Name = "Serbian Traditional Cuisine Tour",
                    City = "Nis",
                    Country = "Serbia",
                    Duration = "4 hours",
                    MaxPeople = 10,
                    Language = "English"
                },
                new TourNotificationDto
                {
                    Name = "Belgrade Nightlife Experience",
                    City = "Belgrade",
                    Country = "Serbia",
                    Duration = "3 hours",
                    MaxPeople = 15,
                    Language = "English"
                },
                new TourNotificationDto
                {
                    Name = "Fruska Gora Hiking Trip",
                    City = "Sremski Karlovci",
                    Country = "Serbia",
                    Duration = "6 hours",
                    MaxPeople = 8,
                    Language = "Serbian"
                }
            };

            BackCommand = new RelayCommand(_ => NavigateBackAction?.Invoke());
            
        }
    }

  
    public class TourNotificationDto
    {
        public string Name { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Duration { get; set; }
        public int MaxPeople { get; set; }
        public string Language { get; set; }
    }
}