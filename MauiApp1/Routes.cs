using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp1
{
    internal class Routes
    {
        // الصفحات الجذرية (التبويبات في AppShell.xaml)
        // Home يقابل صفحة HomePage في AppShell.xaml
        public const string Home = "home";
        public const string Bookings = "bookings";
        public const string Messages = "messages";
        public const string Profile = "profile";

        // الصفحات الفرعية التي تُفتح فوق الصفحات الجذرية (تُسجل في AppShell.xaml.cs)
        public const string TechnicianDetail = "techniciandetail";
        public const string TechniciansList = "technicianslist";
        public const string Notifications = "notifications";

        // للرجوع صفحة واحدة للخلف
        public const string Back = "..";
    }
}