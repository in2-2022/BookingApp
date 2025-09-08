using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using System.Windows.Documents;

namespace BookingApp.Services
{
    internal class GuideService : IGuideRepository
    {
        private readonly IGuideRepository _guideRepository;

        public GuideService()
        {
            _guideRepository = Injector.CreateInstance<IGuideRepository>();
        }

        public Guide GetGuideByUsername(string username)
        {
            return _guideRepository.GetGuideByUsername(username);
        }
        
    }
}