using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Services;

namespace BookingApp.Presentation.View
{
    public partial class OwnerHomePage : Page
    {
        private readonly User _user;

        public OwnerHomePage(User user)
        {
            InitializeComponent();
            _user = user;
        }
    }
}
