using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Navigation;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.Services;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel;

public class MyRequestsPageViewModel : ViewModelBase
    {
        private readonly int _touristId;
        private readonly TourRequestService _service;

        public ObservableCollection<TourRequest> Requests { get; set; }

        // Commands
        public ICommand CreateNewRequestCommand { get; }
        public ICommand BackCommand { get; }
        
        public ICommand NavigateToStatisticsCommand { get; }

        // Delegati za navigaciju, postavljeni iz Page-a
        public Action? NavigateToCreateRequest { get; set; }
        public Action? GoBackAction { get; set; }
        
        public Action? NavigateToStatisticsAction { get; set; }

        public MyRequestsPageViewModel(int touristId)
        {
            _touristId = touristId;
            _service = new TourRequestService();

            Requests = new ObservableCollection<TourRequest>(_service.GetByTouristId(_touristId));

            CreateNewRequestCommand = new RelayCommand(_ => NavigateToCreateRequest?.Invoke());
            BackCommand = new RelayCommand(_ => GoBackAction?.Invoke());
            NavigateToStatisticsCommand = new RelayCommand(_ => NavigateToStatisticsAction?.Invoke());
        }

        public void RefreshRequests()
        {
            Requests.Clear();
            foreach (var req in _service.GetByTouristId(_touristId))
                Requests.Add(req);
        }
    }


