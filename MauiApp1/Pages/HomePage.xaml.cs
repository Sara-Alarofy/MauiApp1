using System.Collections.ObjectModel;

namespace MauiApp1.Pages;

public partial class HomePage : ContentPage
{
    private List<TechnicianCard> _allTechnicians = new();
    private string _selectedCategory = "الكل";

    public ObservableCollection<TechnicianCard> FilteredTechnicians { get; set; } = new();

    public HomePage()
    {
        InitializeComponent();
        LoadDummyTechnicians();
        TechniciansCollection.ItemsSource = FilteredTechnicians;
    }

    private void LoadDummyTechnicians()
    {
        _allTechnicians = new List<TechnicianCard>
        {
            new TechnicianCard
            {
                Name = "أحمد الفيتوري",
                Category = "تكييف",
                IconGlyph = "❄️",
                BadgeBgColor = "#E7F1FF",
                RatingText = "★ 4.9 (42)",
                PriceText = "يبدأ من 80 د.ل"
            },
            new TechnicianCard
            {
                Name = "سالم البرعصي",
                Category = "سباكة",
                IconGlyph = "💧",
                BadgeBgColor = "#E6F7F2",
                RatingText = "★ 4.8 (31)",
                PriceText = "يبدأ من 60 د.ل"
            },
            new TechnicianCard
            {
                Name = "محمود الورفلي",
                Category = "كهرباء",
                IconGlyph = "⚡",
                BadgeBgColor = "#FFF4E5",
                RatingText = "★ 5.0 (55)",
                PriceText = "يبدأ من 75 د.ل"
            },
            new TechnicianCard
            {
                Name = "عمر الشريف",
                Category = "نجارة",
                IconGlyph = "🪚",
                BadgeBgColor = "#F3E8FF",
                RatingText = "★ 4.7 (19)",
                PriceText = "يبدأ من 90 د.ل"
            }
        };

        ApplyFilters();
    }

    private void OnCategoryTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is string category)
        {
            _selectedCategory = category;
            ApplyFilters();
        }
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void ApplyFilters()
    {
        string query = (SearchBarControl?.Text ?? string.Empty).Trim().ToLower();
        FilteredTechnicians.Clear();

        var matches = _allTechnicians.Where(t =>
        {
            bool categoryMatch = _selectedCategory == "الكل" || t.Category == _selectedCategory;
            bool textMatch = string.IsNullOrWhiteSpace(query) ||
                             t.Name.ToLower().Contains(query) ||
                             t.Category.ToLower().Contains(query);
            return categoryMatch && textMatch;
        });

        foreach (var item in matches)
        {
            FilteredTechnicians.Add(item);
        }
    }

    private async void OnBookClicked(object sender, EventArgs e)
    {
        if (sender is not Button btn || btn.CommandParameter is not TechnicianCard tech)
            return;

        bool goBookings = await DisplayAlert(
            "تأكيد طلب الحجز",
            $"تم تسجيل طلبكِ مع ({tech.Name}) في قسم ({tech.Category}). هل تحبين الانتقال لصفحة الحجوزات؟",
            "الذهاب للحجوزات",
            "حسناً");

        if (goBookings && Shell.Current != null)
        {
            await Shell.Current.GoToAsync("//Bookings");
        }
    }
}

public class TechnicianCard
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string IconGlyph { get; set; } = "🛠";
    public string BadgeBgColor { get; set; } = "#E6F7F2";
    public string RatingText { get; set; } = string.Empty;
    public string PriceText { get; set; } = string.Empty;
}