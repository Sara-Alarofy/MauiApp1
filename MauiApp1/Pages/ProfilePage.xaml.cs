namespace MauiApp1.Pages;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }
    private async void OnEditProfileClicked(object sender, EventArgs e)
    {
        await DisplayAlert("الملف الشخصي", "سيتم فتح شاشة تعديل البيانات.", "موافق");
    }

    private async void OnMyBookingsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//Bookings");
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("الإعدادات", "إعدادات الحساب والتطبيق.", "موافق");
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("تسجيل الخروج", "هل أنتِ متأكدة من تسجيل الخروج؟", "نعم", "إلغاء");
        if (!confirm)
            return;

        if (Application.Current?.Windows.Count > 0)
        {
            Application.Current.Windows[0].Page = new AppShell();
        }
    }
}