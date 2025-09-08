using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;  // Add this line for CallerMemberName
using BookingApp.Commands;
using System.Windows.Input;
using BookingApp.ViewModels;
using System.Linq;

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
                    if (string.IsNullOrWhiteSpace(_name) || _name == null || _name.Equals("Name"))
                    {
                        AddError(nameof(Name), "You must fill in the name.");
                    }
                    else if (_name.Any(char.IsDigit))
                    {
                        AddError(nameof(Name), "Name cannot start with a number.");
                    }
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

                    if (string.IsNullOrWhiteSpace(_surname) || _surname == null || _surname.Equals("Surname"))
                    {
                        AddError(nameof(Surname), "You must fill in the surname.");
                    }
                    else if (_surname.Any(char.IsDigit))
                    {
                        AddError(nameof(Surname), "Surname cannot start with a number.");
                    }
                }
            }
        }

        public int Age
        {
            get => _age;
            set => SetProperty(ref _age, value);
        }

        protected override void OnPropertyChanged(string propertyName)
        {
            base.OnPropertyChanged(propertyName);
        }

        protected override bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(storage, value))
            {
                return false;
            }
            storage = value;
            OnPropertyChanged(propertyName);
            return true;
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
