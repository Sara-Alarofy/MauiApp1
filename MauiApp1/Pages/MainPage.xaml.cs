using MauiApp1.Models;
using MauiApp1.PageModels;

namespace MauiApp1.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
        // هذه هي اول زر يظهر في البداية يحتوي على  جمله "ابدأ الان " ة
        private async void OnStartClicked (object sender, EventArgs e)
        {
            await DisplayAlert ("Counter Clicked", "You clicked the counter button!", "موافق ");
        }
    }
}
