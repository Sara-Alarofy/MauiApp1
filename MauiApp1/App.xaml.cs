using MauiApp1;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;
using System.Text.Json;

namespace MauiApp1
{
    public partial class App : Application
    {
        private const string DraftKey = "draft_snapshot_v1";
        public App()
        {
            InitializeComponent();
            MainPage = new AppShell();

        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState); 

            window.Created += (s, e) =>
                Debug.WriteLine("[Lifecycle] Created");

            window.Activated += (s, e) =>
                Debug.WriteLine("[Lifecycle] Activated");

            window.Deactivated += (s, e) =>
                Debug.WriteLine("[Lifecycle] Deactivated");

            window.Stopped += (s, e) =>
                Debug.WriteLine("[Lifecycle] Stopped");

            window.Resumed += (s, e) =>
                Debug.WriteLine("[Lifecycle] Resumed");

            window.Destroying += (s, e) =>
                Debug.WriteLine("[Lifecycle] Destroying");

            return window;
           

            window.Stopped += (_, _) =>
            {
                // استبدلي القيم بحقول أو بيانات المسودة الحالية لديكِ
                var currentSnapshot = new DraftSnapshot(
                    CustomerName: "اسم العميل الحالي",
                    Notes: "ملاحظات الطلب الحالية"
                );
                App.SaveDraft(currentSnapshot);
            };

            return window;
        
        }  // الدالة الخاصة بالحفظ و التحميل
        public static void SaveDraft(DraftSnapshot snapshot)
        {
            string json = JsonSerializer.Serialize(snapshot);
            Preferences.Default.Set(DraftKey, json);
        }

        public static DraftSnapshot? LoadDraft()
        {
            string json = Preferences.Default.Get(DraftKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
                return null;

            return JsonSerializer.Deserialize<DraftSnapshot>(json);
        }

        public static void ClearDraft()
        {
            Preferences.Default.Remove(DraftKey);
        }
    }
}