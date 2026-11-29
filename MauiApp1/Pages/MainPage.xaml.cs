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
            await Navigation.PushAsync(new LoginPage());
                                                         //مكان الذي تم فبه ربط الصفحة الترحبية  بالصفحة تسجيل الدخول 
            Application.Current.MainPage = new NavigationPage(new LoginPage());
        }
    }
}
