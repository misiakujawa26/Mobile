using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Extensions.DependencyInjection;
using BeFit.Mobile.Models;

namespace BeFit.Mobile.Services
{
    public static class AuthService
    {
       
        public static string CurrentUsername { get; private set; }
        public static string CurrentRole { get; private set; } = "User";

        
        public static bool IsLoggedIn => !string.IsNullOrEmpty(CurrentUsername);

        public static async Task<bool> LoginAsync(string username, string password)
        {
            var databaseService = Application.Current.Handler.MauiContext.Services.GetService<DatabaseService>();
            if (databaseService == null) return false;

            User user = await databaseService.GetUserAsync(username, password);

            if (user != null)
            {
                CurrentUsername = user.Username;
                CurrentRole = user.Role;
                return true;
            }
            return false;
        }

        public static async Task<bool> RegisterAsync(string username, string password)
        {
            var databaseService = Application.Current.Handler.MauiContext.Services.GetService<DatabaseService>();
            if (databaseService == null) return false;

            return await databaseService.RegisterUserAsync(username, password);
        }

        public static void Logout()
        {
            CurrentUsername = null;
            CurrentRole = "User";
        }
    }
}