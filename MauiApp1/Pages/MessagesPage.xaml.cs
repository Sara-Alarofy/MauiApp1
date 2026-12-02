using System.Collections.ObjectModel;

namespace MauiApp1.Pages;

public partial class MessagesPage : ContentPage
{
    private List<MessageThread> _allThreads = new();
    public ObservableCollection<MessageThread> FilteredThreads { get; set; } = new();

    public MessagesPage()
    {
        InitializeComponent();
        LoadDummyMessages();
        MessagesCollection.ItemsSource = FilteredThreads;
    }

    private void LoadDummyMessages()
    {
        _allThreads = new List<MessageThread>
        {
            new MessageThread
            {
                SenderName = "أحمد الفيتوري",
                AvatarText = "أ ف",
                Specialty = "فني تكييف وتبريد",
                LastMessage = "تمام أختي، نكون عندك الساعة 10:30 الصبح لفحص المكيف.",
                TimeLabel = "10:15 ص",
                UnreadCount = 2
            },
            new MessageThread
            {
                SenderName = "سالم البرعصي",
                AvatarText = "س ب",
                Specialty = "سباكة وصيانة صحية",
                LastMessage = "وصلتني صورة التسريب، محتاج جلدة وصمام تغيير بس.",
                TimeLabel = "أمس",
                UnreadCount = 0
            },
            new MessageThread
            {
                SenderName = "محمود الورفلي",
                AvatarText = "م و",
                Specialty = "كهرباء وتمديدات",
                LastMessage = "تم إنهاء العمل بنجاح، لو احتجتِ أي تعديل أنا موجود.",
                TimeLabel = "22 نوفمبر",
                UnreadCount = 0
            }
        };

        ApplyFilter(string.Empty);
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        ApplyFilter(e.NewTextValue ?? string.Empty);
    }

    private void ApplyFilter(string query)
    {
        string q = query.Trim().ToLower();
        FilteredThreads.Clear();

        var results = string.IsNullOrWhiteSpace(q)
            ? _allThreads
            : _allThreads.Where(t =>
                t.SenderName.ToLower().Contains(q) ||
                t.Specialty.ToLower().Contains(q) ||
                t.LastMessage.ToLower().Contains(q));

        foreach (var item in results)
        {
            FilteredThreads.Add(item);
        }
    }

    private async void OnOpenChatClicked(object sender, EventArgs e)
    {
        if (sender is not Button btn || btn.CommandParameter is not MessageThread thread)
            return;

        thread.UnreadCount = 0;

        string? reply = await DisplayPromptAsync(
            $"محادثة مع {thread.SenderName}",
            $"{thread.Specialty}\n\nآخر رسالة:\n{thread.LastMessage}",
            "إرسال",
            "إغلاق",
            placeholder: "اكتبي رسالتكِ هنا...");

        if (!string.IsNullOrWhiteSpace(reply))
        {
            thread.LastMessage = $"أنتِ: {reply.Trim()}";
            thread.TimeLabel = "الآن";
            ApplyFilter(SearchMessagesBar.Text ?? string.Empty);
        }
    }
}

public class MessageThread
{
    public string SenderName { get; set; } = string.Empty;
    public string AvatarText { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string LastMessage { get; set; } = string.Empty;
    public string TimeLabel { get; set; } = string.Empty;
    public int UnreadCount { get; set; }
    public bool HasUnread => UnreadCount > 0;
}