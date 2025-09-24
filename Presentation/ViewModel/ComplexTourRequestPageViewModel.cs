using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel
{
    public class ComplexTourRequestPageViewModel : ViewModelBase
    {
        // Naziv kompleksne ture
        private string _name;
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        // Lista delova (Part) kompleksne ture
        public ObservableCollection<TourRequestPart> Parts { get; set; }

        // Komande
        public ICommand EditPartCommand { get; }
        public ICommand DeletePartCommand { get; }
        public ICommand AddNewPartCommand { get; }
        public ICommand BackCommand { get; }

        // Delegat za back navigaciju
        public Action? GoBackAction { get; set; }
        
        // Nova delegacija za navigaciju ka CreateTourRequestPage
        public Action? NavigateToCreateTourRequestPage { get; set; }


        public ComplexTourRequestPageViewModel(MyRequestsPageViewModel.ComplexTourRequestDummy complexRequest)
        {
            Name = complexRequest.Name;

            // Dummy podaci za delove
            Parts = new ObservableCollection<TourRequestPart>
            {
                new TourRequestPart { PartHeader = "Part 1", Name = "Tour A", Location = new Location { City = "Paris", Country = "France" }, Duration = 3, Language = "English", Status = "Accepted" },
                new TourRequestPart { PartHeader = "Part 2", Name = "Tour B", Location = new Location { City = "Rome", Country = "Italy" }, Duration = 2, Language = "Italian", Status = "OnHold" },
                new TourRequestPart { PartHeader = "Part 3", Name = "Tour C", Location = new Location { City = "Berlin", Country = "Germany" }, Duration = 4, Language = "German", Status = "OnHold" }
            };

            // Komande
            EditPartCommand = new RelayCommand(param =>
            {
                if (param is TourRequestPart part)
                {
                    // Ovde ide logika za edit, za sada samo MessageBox
                    System.Windows.MessageBox.Show($"Edit {part.Name}");
                }
            });

            DeletePartCommand = new RelayCommand(param =>
            {
                if (param is TourRequestPart part)
                {
                    Parts.Remove(part);
                }
            });

            // Dugme Add New Part sada ide na CreateTourRequestPage
            AddNewPartCommand = new RelayCommand(_ =>
            {
                NavigateToCreateTourRequestPage?.Invoke();
            });

            BackCommand = new RelayCommand(_ => GoBackAction?.Invoke());
        }
    }

    // Model za deo kompleksnog zahteva
    public class TourRequestPart
    {
        public string PartHeader { get; set; } = "";
        public string Name { get; set; } = "";
        public Location Location { get; set; } = new Location();
        public int Duration { get; set; }
        public string Language { get; set; } = "";
        
        public string Status { get; set; }
    }

    // Lokacija
    public class Location
    {
        public string City { get; set; } = "";
        public string Country { get; set; } = "";
    }
}
