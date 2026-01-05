using BlazorAdminDashboard.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BlazorAdminDashboard.Services
{
    public class DashboardState
    {
        public List<UserDto> Users { get; private set; } = new();

        public event Action? OnChange;

        public DashboardState()
        {
            Users = new List<UserDto>
            {
                new UserDto { Id = 1, Name = "Admin", Email = "admin@test.com", Role = "Admin", IsActive = true },
                new UserDto { Id = 2, Name = "John", Email = "john@test.com", Role = "User", IsActive = true },
                new UserDto { Id = 3, Name = "Sara", Email = "sara@test.com", Role = "User", IsActive = false }
            };
        }

        public DashboardStats GetStats()
        {
            return new DashboardStats
            {
                TotalUsers = Users.Count,
                ActiveUsers = Users.Count(x => x.IsActive),
                InactiveUsers = Users.Count(x => !x.IsActive),

                TotalOrders = 340,
                TotalRevenue = 75000,

                MonthlyStats = new List<MonthlyStat>
                {
                    new() { Month = "Jan", Users = 20, Orders = 50, Revenue = 10000 },
                    new() { Month = "Feb", Users = 30, Orders = 70, Revenue = 15000 },
                    new() { Month = "Mar", Users = 40, Orders = 90, Revenue = 20000 },
                    new() { Month = "Apr", Users = 30, Orders = 60, Revenue = 30000 }
                }
            };
        }

        public void AddUser(UserDto user)
        {
            user.Id = Users.Max(x => x.Id) + 1;
            Users.Add(user);
            Notify();
        }

        public void UpdateUser(UserDto user)
        {
            var existing = Users.First(x => x.Id == user.Id);
            existing.Name = user.Name;
            existing.Email = user.Email;
            existing.Role = user.Role;
            existing.IsActive = user.IsActive;
            Notify();
        }

        public void DeleteUser(int id)
        {
            Users.RemoveAll(x => x.Id == id);
            Notify();
        }

        private void Notify() => OnChange?.Invoke();
    }
}
