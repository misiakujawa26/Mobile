using BeFit.Mobile.Models;
using BeFit.Mobile.Services;
using System.ComponentModel.DataAnnotations; 

namespace BeFit.Mobile.Views;

public partial class SessionsListPage : ContentPage
{
    private readonly DatabaseService _databaseService;
    private WorkoutSession _sessionToEdit = null;

    public SessionsListPage()
    {
        InitializeComponent();
        _databaseService = Application.Current.Handler.MauiContext.Services.GetService<DatabaseService>();
    }

    
    private bool IsValid(object model, out List<ValidationResult> results)
    {
        var context = new ValidationContext(model, serviceProvider: null, items: null);
        results = new List<ValidationResult>();
        return Validator.TryValidateObject(model, context, results, true);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        WelcomeLabel.Text = $"Treningi: {AuthService.CurrentUsername}";
        var exercises = await _databaseService.GetExerciseTypesAsync();
        ExercisePicker.ItemsSource = exercises.Select(e => e.Name).ToList();
        await RefreshSessions();
    }

    private async Task RefreshSessions()
    {
        SessionsListView.ItemsSource = await _databaseService.GetSessionsForUserAsync(AuthService.CurrentUsername);
    }

    private async void OnAddSessionClicked(object sender, EventArgs e)
    {
        
        var sessionData = new WorkoutSession
        {
            Username = AuthService.CurrentUsername,
            ExerciseName = ExercisePicker.SelectedItem?.ToString() ?? string.Empty,
            Date = SessionDatePicker.Date,
            StartTime = StartTimePicker.Time,
            EndTime = EndTimePicker.Time
        };

        
        if (_sessionToEdit != null) sessionData.Id = _sessionToEdit.Id;

   
        if (!IsValid(sessionData, out var validationResults))
        {
            await DisplayAlert("B³¹d walidacji", validationResults.FirstOrDefault()?.ErrorMessage, "OK");
            return;
        }

     
        await _databaseService.SaveSessionAsync(sessionData);

     
        if (_sessionToEdit != null)
        {
            _sessionToEdit = null;
            SaveButton.Text = "Zapisz trening";
        }

        await DisplayAlert("Sukces", "Trening zapisany!", "OK");
        await RefreshSessions();
    }

    private void OnEditSessionClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        _sessionToEdit = button?.CommandParameter as WorkoutSession;

        if (_sessionToEdit != null)
        {
            ExercisePicker.SelectedItem = _sessionToEdit.ExerciseName;
            SessionDatePicker.Date = _sessionToEdit.Date;
            StartTimePicker.Time = _sessionToEdit.StartTime;
            EndTimePicker.Time = _sessionToEdit.EndTime;

            SaveButton.Text = "Aktualizuj trening";
        }
    }

    private async void OnDeleteSessionClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var session = button?.CommandParameter as WorkoutSession;

        if (session != null)
        {
            bool confirm = await DisplayAlert("Potwierdzenie", $"Usun¹æ sesjê: {session.ExerciseName}?", "Tak", "Nie");
            if (confirm)
            {
                await _databaseService.DeleteSessionAsync(session);
                await RefreshSessions();
            }
        }
    }
}