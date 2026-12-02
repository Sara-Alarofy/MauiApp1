namespace MauiApp1.Pages;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }

    private async void OnEditProfileClicked(object sender, EventArgs e)
    {
        string? newName = await DisplayPromptAsync(
            "تعديل الاسم",
            "أدخلي الاسم الجديد:",
            "حفظ",
            "إلغاء",
            initialValue: UserNameLabel.Text);

        if (!string.IsNullOrWhiteSpace(newName))
        {
            UserNameLabel.Text = newName.Trim();
        }

        string? newPhone = await DisplayPromptAsync(
            "تعديل رقم الهاتف",
            "أدخلي رقم الهاتف:",
            "حفظ",
            "إلغاء",
            initialValue: UserPhoneLabel.Text,
            keyboard: Keyboard.Telephone);

        if (!string.IsNullOrWhiteSpace(newPhone))
        {
            UserPhoneLabel.Text = newPhone.Trim();
        }
    }

    private async void OnMyBookingsClicked(object sender, EventArgs e)
    {
        if (Shell.Current != null)
        {
            await Shell.Current.GoToAsync("//Bookings");
        }
    }

    private async void OnSupportClicked(object sender, EventArgs e)
    {
        await DisplayAlert("المساعدة والدعم", "للتواصل مع فريق الدعم الفني: support@technicians.app", "موافق");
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