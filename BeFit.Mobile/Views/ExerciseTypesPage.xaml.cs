using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // Wymagane dla walidacji
using Microsoft.Maui.Controls;
using BeFit.Mobile.Models;
using BeFit.Mobile.Services;

namespace BeFit.Mobile.Views
{
    public partial class ExerciseTypesPage : ContentPage
    {
        private readonly DatabaseService _databaseService;

        public ExerciseTypesPage()
        {
            InitializeComponent();
            _databaseService = Application.Current.Handler.MauiContext.Services.GetService<DatabaseService>();
        }

        // Metoda pomocnicza do walidacji
        private bool IsValid(object model, out List<ValidationResult> results)
        {
            var context = new ValidationContext(model, serviceProvider: null, items: null);
            results = new List<ValidationResult>();
            return Validator.TryValidateObject(model, context, results, true);
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Dynamiczne sprawdzanie uprawnieñ
            bool isLoggedIn = !string.IsNullOrEmpty(AuthService.CurrentUsername);
            bool isAdmin = AuthService.CurrentRole == "Administrator";

            // Panel widoczny tylko dla zalogowanego administratora
            AdminPanel.IsVisible = isLoggedIn && isAdmin;

            await RefreshList();
        }

        private async Task RefreshList()
        {
            ExercisesListView.ItemsSource = await _databaseService.GetExerciseTypesAsync();
        }

        private async void OnAddExerciseClicked(object sender, EventArgs e)
        {
            var newExercise = new ExerciseType { Name = NewExerciseEntry.Text?.Trim() };

            // Walidacja nazwy æwiczenia
            if (!IsValid(newExercise, out var validationResults))
            {
                await DisplayAlert("B³¹d walidacji", validationResults.FirstOrDefault()?.ErrorMessage, "OK");
                return;
            }

            await _databaseService.SaveExerciseTypeAsync(newExercise);

            NewExerciseEntry.Text = string.Empty;
            await RefreshList();
        }

        private async void OnDeleteExerciseClicked(object sender, EventArgs e)
        {
            // Zabezpieczenie przed usuniêciem przez osobê nieuprawnion¹
            if (AuthService.CurrentRole != "Administrator")
            {
                await DisplayAlert("Brak uprawnieñ", "Tylko administrator mo¿e usuwaæ æwiczenia.", "OK");
                return;
            }

            var button = sender as Button;
            var exercise = button?.CommandParameter as ExerciseType;

            if (exercise != null)
            {
                bool confirm = await DisplayAlert("Potwierdzenie", $"Czy chcesz usun¹æ æwiczenie: {exercise.Name}?", "Tak", "Nie");
                if (confirm)
                {
                    await _databaseService.DeleteExerciseTypeAsync(exercise);
                    await RefreshList();
                }
            }
        }
    }
}