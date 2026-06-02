using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.Maui.Controls;
using BeFit.Mobile.Services;
using BeFit.Mobile.Models;

namespace BeFit.Mobile.Views
{
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage()
        {
            InitializeComponent();
            
        }

        private bool IsValid(object model, out List<ValidationResult> results)
        {
            var context = new ValidationContext(model, serviceProvider: null, items: null);
            results = new List<ValidationResult>();
            return Validator.TryValidateObject(model, context, results, true);
        }

        private async void OnRegisterBtnClicked(object sender, EventArgs e)
        {
            var newUser = new User
            {
                Username = RegUsernameEntry.Text,
                Password = RegPasswordEntry.Text
            };

            if (!IsValid(newUser, out var validationResults))
            {
                await DisplayAlert("B³¹d walidacji", validationResults.FirstOrDefault()?.ErrorMessage, "OK");
                return;
            }

            if (RegPasswordEntry.Text != ConfirmPasswordEntry.Text)
            {
                await DisplayAlert("B³¹d", "Podane has³a nie s¹ identyczne!", "OK");
                return;
            }

            var button = sender as Button;
            if (button != null) button.IsEnabled = false;

            try
            {
                bool success = await AuthService.RegisterAsync(newUser.Username, newUser.Password);

                if (success)
                {
                    await DisplayAlert("Sukces!", "Konto zosta³o za³o¿one.", "OK");
                    await Navigation.PopAsync();
                }
                else
                {
                    await DisplayAlert("B³¹d", "Ta nazwa u¿ytkownika jest ju¿ zajêta!", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("B³¹d krytyczny", "Wyst¹pi³ b³¹d: " + ex.Message, "OK");
            }
            finally
            {
                if (button != null) button.IsEnabled = true;
            }
        }

        
        private async void OnViewExercisesClicked(object sender, EventArgs e)
        {
           
            //await Shell.Current.GoToAsync("ExerciseTypesPage");
            await Navigation.PushAsync(new ExerciseTypesPage());
        }

        private async void OnBackToLoginClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}