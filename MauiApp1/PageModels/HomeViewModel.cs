using GalaSoft.MvvmLight.Views;
using Glimpse.AspNet.Tab;
using MauiApp1.Models;
using INavigationService = MauiApp1.Services.INavigationService;

namespace MauiApp1.PageModels
{
    public class HomeViewModel
    {
        readonly INavigationService _nav;

        public HomeViewModel(INavigationService nav)
        {
            _nav = nav;
        }

        public IReadOnlyList<Technician> FeaturedTechnicians { get; private set; } = [];

     

        public Task OpenTechnicianDetailAsync(int id)
            => _nav.GoToAsync($"{Routes.TechnicianDetail}?id={id}");

        public Task OpenCategoryAsync(string category)
            => _nav.GoToAsync($"{Routes.TechniciansList}?category={Uri.EscapeDataString(category)}");

        public Task OpenAllTechniciansAsync()
            => _nav.GoToAsync(Routes.TechniciansList);

        public Task SearchAsync(string query)
            => _nav.GoToAsync($"{Routes.TechniciansList}?q={Uri.EscapeDataString(query)}");

        public Task OpenNotificationsAsync()
            => _nav.GoToAsync(Routes.Notifications);
    }
}