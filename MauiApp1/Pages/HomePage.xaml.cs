using MauiApp1.Models;

namespace MauiApp1.Pages;
public partial class HomePage : ContentPage
{
    readonly HomeViewModel _vm;
    bool _busy; // لمنع فتح صفحتين عند النقر السريع مرتين 
    public HomePage(HomeViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
       // await _vm.LoadAsync();
        FeaturedTechniciansList.ItemsSource = _vm.FeaturedTechnicians;
    }

    async void OnTechnicianTapped(object? sender, TappedEventArgs e)
    {
        if (_busy || (sender as BindableObject)?.BindingContext is not Technician tech)
            return;

        _busy = true;
        try
        {
            // تمرير الـ ID فقط وليس الكائن بالكامل (Lab 4)
            await _vm.OpenTechnicianDetailAsync(tech.Id);
        }
        finally
        {
            _busy = false;
        }
    }

    async void OnCategoryTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is string category)
            await _vm.OpenCategoryAsync(category);
    }

    async void OnViewAllTapped(object? sender, TappedEventArgs e)
        => await _vm.OpenAllTechniciansAsync();

    async void OnSearchCompleted(object? sender, EventArgs e)
        => await _vm.SearchAsync(SearchEntry.Text ?? "");

    async void OnNotificationsClicked(object? sender, EventArgs e)
        => await _vm.OpenNotificationsAsync();
}