using MentalHealthApp.Models;
using SQLite;

namespace MentalHealthApp.Services
{
    public class MoodDatabase
    {
        private SQLiteAsyncConnection? _database;

        private async Task InitAsync()
        {
            if (_database is not null)
                return;

  

            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "MoodEntries.db3");

            System.IO.File.Delete(dbPath);

            _database = new SQLiteAsyncConnection(dbPath,
                SQLiteOpenFlags.ReadWrite |
                SQLiteOpenFlags.Create |
                SQLiteOpenFlags.SharedCache);

            await _database.CreateTableAsync<MoodEntry>();
        }

        // MOCK DATA FOR DATABASE
        private async Task SeedMockDataAsync()
        {
            var moods = new[] { "😊", "😢", "😠", "😐", "😰" };
            var notes = new[] { "Had an amazing day!", "Felt a bit down.", "Really annoyed today.", "Just a regular day.", "Felt pretty anxious." };
            var rand = new Random();

            var startDate = new DateTime(2026, 6, 1);
            var endDate = new DateTime(2026, 7, 11);

            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                int index = rand.Next(moods.Length);
                await _database!.InsertAsync(new MoodEntry
                {
                    Date = date,
                    Mood = moods[index],
                    Note = notes[index]
                });
            }
        }

        public async Task<int> SaveMoodAsync(MoodEntry mood)
        {
            await InitAsync();
            return await _database!.InsertAsync(mood);
        }

        public async Task<MoodEntry?> GetMoodByDateAsync(DateTime date)
        {
            await InitAsync();
            // Match on the calendar date (ignoring time)
            var all = await _database!.Table<MoodEntry>().ToListAsync();
            return all.FirstOrDefault(m => m.Date.Date == date.Date);
        }

        public async Task<List<MoodEntry>> GetMoodsForDateRangeAsync(
            DateTime startDate, DateTime endDate)
        {
            await InitAsync();
            var all = await _database!.Table<MoodEntry>().ToListAsync();
            return all
                .Where(m => m.Date.Date >= startDate.Date && m.Date.Date <= endDate.Date)
                .ToList();
        }
    }
}
