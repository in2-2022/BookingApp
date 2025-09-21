using BookingApp.Model;
using BookingApp.Repository;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using BookingApp.View;

namespace BookingApp.Presentation.View
{
    /// <summary>
    /// Interaction logic for SignInForm.xaml
    /// </summary>
    public partial class SignInForm : Window
    {

        private readonly UserRepository _repository;

        private string _username;
        public string Username
        {
            get => _username;
            set
            {
                if (value != _username)
                {
                    _username = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public SignInForm()
        {
            InitializeComponent();
            DataContext = this;
            _repository = new UserRepository();
        }

        private void SignIn(object sender, RoutedEventArgs e)
        {
            User user = _repository.GetByUsername(Username);
            if (user != null)
            {
                if(user.Password == txtPassword.Password)
                {
                   // CommentsOverview commentsOverview = new CommentsOverview(user);
                   // commentsOverview.Show();
                   // Close();
                    ShowOverviewWindow(user);
                    Close();
                } 
                else
                {
                    MessageBox.Show("Wrong password!");
                }
            }
            else
            {
                MessageBox.Show("Wrong username!");
            }
            
        }

        private void ShowOverviewWindow(User user)
        {
            if (user.Role == User.UserRole.Owner)
            {
                // Show Owner Overview
                OwnerOverview ownerOverview = new OwnerOverview(user);
                ownerOverview.Show();
            }  
           if (user.Role == User.UserRole.Guest)
            {
                // Show Guest Overview
                GuestOverview guestOverview = new GuestOverview(user);
                guestOverview.Show();
            }
           else if (user.Role == User.UserRole.Guide)
            {
                // Show Guide Overview
                GuideOverview guideOverview = new GuideOverview(user);
                guideOverview.Show();
            }
            else if (user.Role == User.UserRole.Tourist)
            {
                // Otvori MainWindow i prikaži TouristOverviewPage u Frame-u
                MainWindow mainWindow = new MainWindow(user);
                mainWindow.Show();
                mainWindow.MainFrame.Navigate(new TouristOverview(user));
            }    

        }
    }
}
