using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using BookingApp.Model;
using BookingApp.Repository;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for TourAdder2.xaml
    /// </summary>
    public partial class TourAdder : Window
    {
        public User _user { get; set; }

        private readonly TourRepository _tourRepository;

        private readonly TourTrackingRepository _trackingRepository;

        public TourAdder(User user): this()
        {
            _user = user;
        }

        public TourAdder() {
            InitializeComponent();
        }

        public TourAdder(User user, TourRepository tourRepository, TourTrackingRepository trackingRepository): this()
        {
            _user = user;
            _tourRepository = tourRepository;
            _trackingRepository = trackingRepository;
        }

        private void AddKeyPoint(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(KeyPointTextBox.Text))
            {
                KeyPointListBox.Items.Add(KeyPointTextBox.Text);
                KeyPointTextBox.Clear();
            }
            else
            {
                MessageBox.Show("Please enter a key point.");
            }
        }
        private void RemoveKeyPoint(object sender, RoutedEventArgs e)
        {
            if (KeyPointListBox.SelectedItem != null)
            {
                KeyPointListBox.Items.Remove(KeyPointListBox.SelectedItem);
            }
            else
            {
                MessageBox.Show("Please select a key point to remove.");
            }
        }

        private void AddStartDate(object sender, RoutedEventArgs e)
        {
            if (StartDatePicker.SelectedDate.HasValue)
            {
                StartDateTextBox.Text = StartDatePicker.SelectedDate.Value.ToString("d");
            }
            else
            {
                MessageBox.Show("Please select a start date.");
            }
        }

        private void RemoveStartDate(object sender, RoutedEventArgs e)
        {
            StartDateTextBox.Clear();
            StartDatePicker.SelectedDate = null;
        }

        private void AddImagePath(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(ImagePathTextBox.Text))
            {
                ImageListBox.Items.Add(ImagePathTextBox.Text);
                ImagePathTextBox.Clear();
            }
            else
            {
                MessageBox.Show("Please enter an image path.");
            }
        }

        private void RemoveImagePath(object sender, RoutedEventArgs e)
        {
            if (ImageListBox.SelectedItem != null)
            {
                ImageListBox.Items.Remove(ImageListBox.SelectedItem);
            }
            else
            {
                MessageBox.Show("Please select an image path to remove.");
            }
        }

        private void SaveTour(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TourNameTextBox.Text))
            {
                MessageBox.Show("Please enter a tour name.");
                return;
            }

            if (KeyPointListBox.Items.Count == 0)
            {
                MessageBox.Show("Please add at least one key point.");
                return;
            }

            if (string.IsNullOrWhiteSpace(StartDateTextBox.Text))
            {
                MessageBox.Show("Please select a start date.");
                return;
            }

            Tour newTour = new Tour
            {
                Name = TourNameTextBox.Text,
                KeyPoints = KeyPointListBox.Items.Cast<string>().ToList(),
                StartDateTime = new List<DateTime>(){ DateTime.Parse(StartDateTextBox.Text)},
                Images = ImageListBox.Items.Cast<string>().ToList(),
                Id = _user.Id
            };

            _tourRepository.AddTour(newTour);

            MessageBox.Show("Tour added successfully!");
            Close();
        }
    }
}
