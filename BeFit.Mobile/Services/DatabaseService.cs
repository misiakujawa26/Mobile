using BeFit.Mobile.Models;
using SQLite;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace BeFit.Mobile.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;
        public DatabaseService() => InitializeAsync();

        private async void InitializeAsync()
        {
            if (_database != null) return;
            _database = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, "befit.db3"));
            await _database.CreateTablesAsync<ExerciseType, WorkoutSession, User>();
        }

        // Metody dla ExerciseTypesPage
        public Task<List<ExerciseType>> GetExerciseTypesAsync() => _database.Table<ExerciseType>().ToListAsync();
        public Task<int> SaveExerciseTypeAsync(ExerciseType e) => e.Id != 0 ? _database.UpdateAsync(e) : _database.InsertAsync(e);
        public Task<int> DeleteExerciseTypeAsync(ExerciseType e) => _database.DeleteAsync(e);

        // Metody dla SessionsListPage
        public Task<List<WorkoutSession>> GetSessionsForUserAsync(string u) => _database.Table<WorkoutSession>().Where(s => s.Username == u).ToListAsync();
        public Task<int> SaveSessionAsync(WorkoutSession s) => s.Id != 0 ? _database.UpdateAsync(s) : _database.InsertAsync(s);
        public Task<int> DeleteSessionAsync(WorkoutSession s) => _database.DeleteAsync(s);
    }
}