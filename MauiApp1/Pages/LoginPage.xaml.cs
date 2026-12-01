namespace MauiApp1.Pages;
public partial class LoginPage : ContentPage
{
    private bool _isPasswordHidden = true;

    public LoginPage()
    {
        InitializeComponent();
        NavigationPage.SetHasNavigationBar(this, false);
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void OnTogglePasswordClicked(object sender, EventArgs e)
    {
        _isPasswordHidden = !_isPasswordHidden;
        PasswordEntry.IsPassword = _isPasswordHidden;
        TogglePasswordButton.Source = _isPasswordHidden ? "eye_off_icon.png" : "eye_icon.png";
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string userInput = EmailOrPhoneEntry.Text?.Trim() ?? string.Empty;
        string password = PasswordEntry.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(userInput) || string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("تنبيه", "يرجى إدخال البريد الإلكتروني أو رقم الهاتف وكلمة المرور.", "موافق");
            return;
        }
        if (!userInput.Contains("@"))
        {
            await DisplayAlert("موافق", " .@ يرجى ادخال بريد الكتروني صحيح و يحتوي على علامه  ","تنبيه");
        }

        await DisplayAlert("نجاح", "تم التحقق من البيانات بنجاح.", "موافق");
        if (Shell.Current != null)  //هذا الكود الخاص بفتح الصفحات و التنقل بينهن 
        {
            await Shell.Current.GoToAsync("//Home");
        }
        else
        {
            Application.Current.MainPage = new AppShell();
        }
    }

    private async void OnForgotPasswordTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("استعادة كلمة المرور", "سيتم إضافة صفحة استعادة كلمة المرور قريباً.", "موافق");
    }

    private async void OnGoogleLoginClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Google", "سيتم ربط تسجيل الدخول عبر Google قريباً.", "موافق");
    }

    private async void OnSignUpTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("إنشاء حساب", "سيتم فتح صفحة إنشاء حساب جديد قريباً.", "موافق");
    }
}