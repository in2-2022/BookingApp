using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using BookingApp.Commands;
using System.Windows.Input;
using BookingApp.ViewModels;
using System.Linq;
using System.Collections.Generic;

namespace BookingApp.ViewModels
{
    public class VisitorDto : ViewModelBase
    {
        private string _name;
        private string _surname;
        private int _age;

        public string Name
        {
            get => _name;
            set
            {
                ClearErrors(nameof(Name));
                if (value != _name)
                {
                    _name = value;
                    var errors = new List<string>();
                    
                    if (string.IsNullOrWhiteSpace(_name) || _name == null || _name.Equals("Name"))
                    {
                        errors.Add("You must fill in the name.");
                    }
                    else if (_name.Any(char.IsDigit))
                    {
                        errors.Add("Name cannot start with a number.");
                    }
                    
                    if (errors.Any())
                    {
                        SetErrors(nameof(Name), errors);
                    }
                    
                    OnPropertyChanged();
                }
            }
        }

        public string Surname
        {
            get => _surname;
            set
            {
                ClearErrors(nameof(Surname));
                if (value != _surname)
                {
                    _surname = value;
                    var errors = new List<string>();

                    if (string.IsNullOrWhiteSpace(_surname) || _surname == null || _surname.Equals("Surname"))
                    {
                        errors.Add("You must fill in the surname.");
                    }
                    else if (_surname.Any(char.IsDigit))
                    {
                        errors.Add("Surname cannot start with a number.");
                    }
                    
                    if (errors.Any())
                    {
                        SetErrors(nameof(Surname), errors);
                    }
                    
                    OnPropertyChanged();
                }
            }
        }

        public int Age
        {
            get => _age;
            set => SetProperty(ref _age, value);
        }

        public ICommand IncreaseAgeCommand => new RelayCommand(_ => IncreaseAge());
        public ICommand DecreaseAgeCommand => new RelayCommand(_ => DecreaseAge());

        private void IncreaseAge()
        {
            Age += 1;
        }

        private void DecreaseAge()
        {
            if (Age > 1)
                Age -= 1;
        }
    }
}