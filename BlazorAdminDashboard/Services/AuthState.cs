namespace BlazorAdminDashboard.Services
{
    public class AuthState
    {
        public string Role { get; private set; } = "Admin";

        public void SwitchToAdmin() => Role = "Admin";
        public void SwitchToUser() => Role = "User";
    }
}
