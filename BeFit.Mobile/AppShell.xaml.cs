using BeFit.Mobile.Services;
using BeFit.Mobile.Views;

namespace BeFit.Mobile
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            Routing.RegisterRoute("ExerciseTypesPage", typeof(ExerciseTypesPage));
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            
            bool confirm = await DisplayAlert("Wylogowanie", "Czy na pewno chcesz się wylogować?", "Tak", "Nie");

            if (confirm)
            {
                
                AuthService.Logout();

                
                Application.Current.MainPage = new NavigationPage(new LoginPage());
            }
        }
    }
}