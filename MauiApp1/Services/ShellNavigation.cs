using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp1.Services
{
    internal class ShellNavigation : INavigationService
    {
        public Task GoToAsync(string route)
       => Shell.Current.GoToAsync(route);

        public Task GoBackAsync()
            => Shell.Current.GoToAsync("..");
    }
}
