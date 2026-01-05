using System;

namespace BlazorAdminDashboard.Services
{
    public class ThemeService
    {
        public string Theme { get; private set; } = "light";

        public event Action? OnChange;

        public void Toggle()
        {
            Theme = Theme == "light" ? "dark" : "light";
            OnChange?.Invoke();
        }
    }
}
