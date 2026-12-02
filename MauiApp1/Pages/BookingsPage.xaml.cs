using System.Collections.ObjectModel;

namespace MauiApp1.Pages;

public partial class BookingsPage : ContentPage
{
    private List<BookingItem> _allBookings = new();
    public ObservableCollection<BookingItem> FilteredBookings { get; set; } = new();

    public BookingsPage()
    {
        InitializeComponent();
        LoadDummyBookings();
        BookingsCollection.ItemsSource = FilteredBookings;
    }

    private void LoadDummyBookings()
    {
        _allBookings = new List<BookingItem>
        {
            new BookingItem
            {
                ServiceTitle = "صيانة مكيف سبليت",
                TechnicianName = "الفني: أحمد الفيتوري",
                BookingDate = "الخميس 5 ديسمبر 2026 - 10:30 ص",
                Price = "80 د.ل",
                Status = "مؤكد",
                StatusBgColor = "#E6F7F2",
                StatusTextColor = "#198754",
                CanCancel = true
            },
            new BookingItem
            {
                ServiceTitle = "إصلاح تسريب مياه",
                TechnicianName = "الفني: سالم البرعصي",
                BookingDate = "السبت 7 ديسمبر 2026 - 04:00 م",
                Price = "60 د.ل",
                Status = "قيد الانتظار",
                StatusBgColor = "#FFF4E5",
                StatusTextColor = "#D97706",
                CanCancel = true
            },
            new BookingItem
            {
                ServiceTitle = "تمديد أسلاك كهربائية",
                TechnicianName = "الفني: محمود الورفلي",
                BookingDate = "الأحد 22 نوفمبر 2026 - 01:00 م",
                Price = "120 د.ل",
                Status = "مكتمل",
                StatusBgColor = "#E9ECEF",
                StatusTextColor = "#495057",
                CanCancel = false
            }
        };

        ApplyFilter("الكل");
    }

    private void OnFilterClicked(object sender, EventArgs e)
    {
        if (sender is not Button clickedButton)
            return;

        // إعادة ضبط ألوان الأزرار
        AllBtn.BackgroundColor = Colors.White;
        AllBtn.TextColor = Color.FromArgb("#243B64");
        PendingBtn.BackgroundColor = Colors.White;
        PendingBtn.TextColor = Color.FromArgb("#243B64");
        ConfirmedBtn.BackgroundColor = Colors.White;
        ConfirmedBtn.TextColor = Color.FromArgb("#243B64");
        CompletedBtn.BackgroundColor = Colors.White;
        CompletedBtn.TextColor = Color.FromArgb("#243B64");

        // تمييز الزر المختار
        clickedButton.BackgroundColor = Color.FromArgb("#243B64");
        clickedButton.TextColor = Colors.White;

        ApplyFilter(clickedButton.Text);
    }

    private void ApplyFilter(string status)
    {
        FilteredBookings.Clear();

        var items = status == "الكل"
            ? _allBookings
            : _allBookings.Where(b => b.Status == status);

        foreach (var item in items)
        {
            FilteredBookings.Add(item);
        }
    }

    private async void OnDetailsClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is BookingItem item)
        {
            await DisplayAlert(
                item.ServiceTitle,
                $"{item.TechnicianName}\nالموعد: {item.BookingDate}\nالتكلفة: {item.Price}\nالحالة: {item.Status}",
                "موافق");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is BookingItem item)
        {
            bool confirm = await DisplayAlert("إلغاء الحجز", $"هل تريدين إلغاء حجز ({item.ServiceTitle})؟", "نعم", "لا");
            if (!confirm)
                return;

            _allBookings.Remove(item);
            FilteredBookings.Remove(item);
        }
    }
}

public class BookingItem
{
    public string ServiceTitle { get; set; } = string.Empty;
    public string TechnicianName { get; set; } = string.Empty;
    public string BookingDate { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusBgColor { get; set; } = "#E9ECEF";
    public string StatusTextColor { get; set; } = "#243B64";
    public bool CanCancel { get; set; }
}