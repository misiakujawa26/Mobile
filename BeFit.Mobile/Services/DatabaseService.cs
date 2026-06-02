
using BeFit.Mobile.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Linq;

namespace BeFit.Mobile.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        public DatabaseService()
        {
            InitializeAsync().SafeFireAndForget();
        }

        private async Task InitializeAsync()
        {
            if (_database != null) return;
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "befit_local_db.db3");
            _database = new SQLiteAsyncConnection(dbPath);
            await _database.CreateTablesAsync<ExerciseType, WorkoutSession, User>();
            await SeedDatabase();
        }

        private async Task SeedDatabase()
        {
            var exerciseCount = await _database.Table<ExerciseType>().CountAsync();
            if (exerciseCount == 0)
            {
                await _database.InsertAllAsync(new[]
                {
                    new ExerciseType { Name = "Przysiad klasyczny" },
                    new ExerciseType { Name = "Wyciskanie sztangi leżąc" },
                    new ExerciseType { Name = "Martwy ciąg" }
                });
            }
        }


        public Task<List<ExerciseType>> GetExerciseTypesAsync() => _database.Table<ExerciseType>().ToListAsync();

        public Task<int> SaveExerciseTypeAsync(ExerciseType exercise) =>
            exercise.Id != 0 ? _database.UpdateAsync(exercise) : _database.InsertAsync(exercise);

        public Task<int> DeleteExerciseTypeAsync(ExerciseType exercise) => _database.DeleteAsync(exercise);


        public Task<List<WorkoutSession>> GetSessionsForUserAsync(string username) =>
            _database.Table<WorkoutSession>().Where(s => s.Username == username).ToListAsync();

        public Task<int> SaveSessionAsync(WorkoutSession session) =>
            session.Id != 0 ? _database.UpdateAsync(session) : _database.InsertAsync(session);

        public Task<int> DeleteSessionAsync(WorkoutSession session) => _database.DeleteAsync(session);

        //// --- Statystyki ---
        //public async Task<int> GetMonthlySetsCount(string exerciseName)
        //{
        //    var startDate = DateTime.Now.AddMonths(-1);
        //    var sessions = await _database.Table<WorkoutSession>()
        //                                  .Where(s => s.ExerciseName == exerciseName && s.Date >= startDate)
        //                                  .ToListAsync();
        //    return sessions.Sum(s => s.Sets);
        //}

        // --- Użytkownicy ---
        public Task<User> GetUserAsync(string username, string password) =>
            _database.Table<User>().Where(u => u.Username.ToLower() == username.ToLower() && u.Password == password).FirstOrDefaultAsync();

        public async Task<bool> RegisterUserAsync(string username, string password)
        {
            var existingUser = await _database.Table<User>().Where(u => u.Username.ToLower() == username.ToLower()).FirstOrDefaultAsync();
            if (existingUser != null) return false;
            await _database.InsertAsync(new User { Username = username, Password = password, Role = "User" });
            return true;
        }
    }

    public static class TaskExtensions
    {
        public static async void SafeFireAndForget(this Task task)
        {
            try { await task; } catch { }
        }
    }
}
