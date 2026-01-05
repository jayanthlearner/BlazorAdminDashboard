using System;

namespace BlazorAdminDashboard.Services
{
    public class SidebarState
    {
        public bool IsCollapsed { get; private set; }

        public event Action? OnChange;

        public void Toggle()
        {
            IsCollapsed = !IsCollapsed;
            OnChange?.Invoke();
        }
    }
}
