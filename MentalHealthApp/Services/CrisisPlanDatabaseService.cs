using Supabase;
using MentalHealthApp.Models;
using Trigger = MentalHealthApp.Models.Trigger;
using Contact = MentalHealthApp.Models.Contact;

namespace MentalHealthApp.Services
{
    public class CrisisPlanDatabaseService
    {
        private readonly Supabase.Client _client;

        public CrisisPlanDatabaseService(Supabase.Client client)
        {
            _client = client;
        }

        private string GetUserIdOrThrow()
        {
            var userId = _client.Auth.CurrentUser?.Id;
            if (string.IsNullOrEmpty(userId))
                throw new InvalidOperationException("Cannot perform operation: no authenticated user session.");
            return userId;
        }

        // Triggers
        public async Task AddTrigger(Trigger trigger)
        {
            trigger.UserId = GetUserIdOrThrow();
            await _client.From<Trigger>().Insert(trigger, new Postgrest.QueryOptions { Returning = Postgrest.QueryOptions.ReturnType.Minimal });
        }

        public async Task<List<Trigger>> GetTriggers()
        {
            var response = await _client.From<Trigger>().Get();
            return response.Models;
        }

        public async Task UpdateTrigger(Trigger trigger)
        {
            trigger.UserId = GetUserIdOrThrow();
            await _client.From<Trigger>().Update(trigger, new Postgrest.QueryOptions { Returning = Postgrest.QueryOptions.ReturnType.Minimal });
        }

        public async Task DeleteTrigger(Trigger trigger)
        {
            await _client.From<Trigger>().Delete(trigger);
        }

        // Strategies
        public async Task AddStrategy(Strategy strategy)
        {
            strategy.UserId = GetUserIdOrThrow();
            await _client.From<Strategy>().Insert(strategy, new Postgrest.QueryOptions { Returning = Postgrest.QueryOptions.ReturnType.Minimal });
        }

        public async Task<List<Strategy>> GetStrategies()
        {
            var response = await _client.From<Strategy>().Get();
            return response.Models;
        }

        public async Task UpdateStrategy(Strategy strategy)
        {
            strategy.UserId = GetUserIdOrThrow();
            await _client.From<Strategy>().Update(strategy, new Postgrest.QueryOptions { Returning = Postgrest.QueryOptions.ReturnType.Minimal });
        }

        public async Task DeleteStrategy(Strategy strategy)
        {
            await _client.From<Strategy>().Delete(strategy);
        }

        // Contacts
        public async Task AddContact(Contact contact)
        {
            contact.UserId = GetUserIdOrThrow();
            await _client.From<Contact>().Insert(contact, new Postgrest.QueryOptions { Returning = Postgrest.QueryOptions.ReturnType.Minimal });
        }

        public async Task<List<Contact>> GetContacts()
        {
            var response = await _client.From<Contact>().Get();
            return response.Models;
        }

        public async Task UpdateContact(Contact contact)
        {
            contact.UserId = GetUserIdOrThrow();
            await _client.From<Contact>().Update(contact, new Postgrest.QueryOptions { Returning = Postgrest.QueryOptions.ReturnType.Minimal });
        }

        public async Task DeleteContact(Contact contact)
        {
            await _client.From<Contact>().Delete(contact);
        }
    }
}