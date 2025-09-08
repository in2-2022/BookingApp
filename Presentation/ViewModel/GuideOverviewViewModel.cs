using BookingApp.Model;
using BookingApp.Services;
using BookingApp.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.ViewModels
{
    public class GuideOverviewViewModel : ViewModelBase
    {
        private readonly GuideService _guideService;

        public GuideOverviewViewModel()
        {
            _guideService = new GuideService();
        }

        public Guide GetGuideByUsername(string username)
        {
            return _guideService.GetGuideByUsername(username);
        }
    }
}