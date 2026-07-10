using SQLite;
using MentalHealthApp.Models;
using Trigger = MentalHealthApp.Models.Trigger;
using Contact = MentalHealthApp.Models.Contact;

namespace MentalHealthApp.Services
{
    public class CrisisPlanDatabaseService
    {
        private SQLiteAsyncConnection _database;

        public CrisisPlanDatabaseService()
        {
            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "crisisplan.db");

            _database =
                new SQLiteAsyncConnection(dbPath);

            _database.CreateTableAsync<Trigger>().Wait();
            _database.CreateTableAsync<Strategy>().Wait();
            _database.CreateTableAsync<Contact>().Wait();
        }

        // Triggers
        public async Task<int> AddTrigger(Trigger trigger) => await _database.InsertAsync(trigger);
        public async Task<List<Trigger>> GetTriggers() => await _database.Table<Trigger>().ToListAsync();
        public async Task<int> UpdateTrigger(Trigger trigger) => await _database.UpdateAsync(trigger);
        public async Task<int> DeleteTrigger(Trigger trigger) => await _database.DeleteAsync(trigger);

        // Strategies
        public async Task<int> AddStrategy(Strategy strategy) => await _database.InsertAsync(strategy);
        public async Task<List<Strategy>> GetStrategies() => await _database.Table<Strategy>().ToListAsync();
        public async Task<int> UpdateStrategy(Strategy strategy) => await _database.UpdateAsync(strategy);
        public async Task<int> DeleteStrategy(Strategy strategy) => await _database.DeleteAsync(strategy);

        // Contacts
        public async Task<int> AddContact(Contact contact) => await _database.InsertAsync(contact);
        public async Task<List<Contact>> GetContacts() => await _database.Table<Contact>().ToListAsync();
        public async Task<int> UpdateContact(Contact contact) => await _database.UpdateAsync(contact);
        public async Task<int> DeleteContact(Contact contact) => await _database.DeleteAsync(contact);
    }
}