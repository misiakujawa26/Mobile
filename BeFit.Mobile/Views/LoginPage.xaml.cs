using System;
using Microsoft.Maui.Controls;
using BeFit.Mobile.Services;

namespace BeFit.Mobile.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string username = UsernameEntry.Text;
            string password = PasswordEntry.Text;

            
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("B≥πd", "Wprowadü login oraz has≥o!", "OK");
                return;
            }

            
            bool isAuthenticated = await AuthService.LoginAsync(username, password);

            if (isAuthenticated)
            {
                await DisplayAlert("Zalogowano", $"Witaj {AuthService.CurrentUsername}! Rola: {AuthService.CurrentRole}", "OK");

                
                Application.Current.MainPage = new AppShell();
            }
            else
            {
                await DisplayAlert("B≥πd autoryzacji", "Niepoprawny login lub has≥o!", "OK");
            }
        }

        
        private async void OnNavigateToRegisterClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RegisterPage());
            ////await Navigation.PushAsync(new ExerciseTypesPage());
        }
    }
}