using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BookingApp.ViewModels
{
    public abstract class ViewModelBase : INotifyPropertyChanged, INotifyDataErrorInfo
    {
        private Dictionary<string, List<string>> _errors = new Dictionary<string, List<string>>();

        public bool HasErrors => _errors.Any(x => x.Value?.Count > 0);

        public event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected virtual bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            ValidateProperty(value, propertyName);
            return true;
        }

        public IEnumerable GetErrors(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
            {
                return _errors.SelectMany(x => x.Value);
            }
            return _errors.ContainsKey(propertyName) ? _errors[propertyName] : Enumerable.Empty<string>();
        }

        public IEnumerable<string> AllErrors => _errors.SelectMany(x => x.Value);

        protected void SetErrors(string propertyName, IEnumerable<string> errors)
        {
            if (errors?.Any() == true)
            {
                _errors[propertyName] = errors.ToList();
            }
            else
            {
                _errors.Remove(propertyName);
            }
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
            OnPropertyChanged(nameof(HasErrors));
            OnPropertyChanged(nameof(AllErrors));
        }

        protected void ClearErrors(string propertyName = null)
        {
            if (string.IsNullOrEmpty(propertyName))
            {
                var propertyNames = _errors.Keys.ToList();
                _errors.Clear();
                foreach (var prop in propertyNames)
                {
                    ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(prop));
                }
            }
            else
            {
                if (_errors.Remove(propertyName))
                {
                    ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
                }
            }
            OnPropertyChanged(nameof(HasErrors));
            OnPropertyChanged(nameof(AllErrors));
        }

        protected virtual void ValidateProperty(object value, string propertyName)
        {
            // Override in derived classes for specific validation logic
        }

        protected void ValidateAllProperties()
        {
            var properties = GetType().GetProperties()
                .Where(p => p.CanRead && p.GetGetMethod().IsPublic);
            foreach (var property in properties)
            {
                ValidateProperty(property.GetValue(this), property.Name);
            }
        }
    }
}