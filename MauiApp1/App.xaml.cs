using MauiApp1;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;

namespace MauiApp1
{
    public partial class App : Application
    {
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
        }
    }
}