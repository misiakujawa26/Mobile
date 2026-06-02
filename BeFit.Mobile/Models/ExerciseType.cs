using SQLite;
using System.ComponentModel.DataAnnotations;

namespace BeFit.Mobile.Models
{
    public class ExerciseType
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa ćwiczenia jest wymagana.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Nazwa musi mieć od 3 do 50 znaków.")]
        public string Name { get; set; } = string.Empty;
    }
}