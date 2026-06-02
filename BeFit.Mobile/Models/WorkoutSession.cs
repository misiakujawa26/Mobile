using SQLite;
using System.ComponentModel.DataAnnotations;

public class WorkoutSession
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Required]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Wybierz nazwę ćwiczenia.")]
    public string ExerciseName { get; set; } = string.Empty;

    [Required]
    public DateTime Date { get; set; } = DateTime.Now;

    [Required]
    public TimeSpan StartTime { get; set; }

    [Required]
    public TimeSpan EndTime { get; set; }
    public int Sets { get; set; }
}