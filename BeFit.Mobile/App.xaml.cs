using BeFit.Mobile.Views; 
using BeFit.Mobile.Services;  
using BeFit.Mobile.Models;    
namespace BeFit.Mobile
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            //MainPage = new NavigationPage(new RegisterPage())

            
            if (AuthService.IsLoggedIn)
            {
                MainPage = new AppShell();
            }
            else
            {
                MainPage = new NavigationPage(new LoginPage()); 
            }
        }
    }
}