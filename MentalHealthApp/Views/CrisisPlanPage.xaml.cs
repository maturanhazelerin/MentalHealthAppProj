using Microsoft.Maui.ApplicationModel.Communication;
using MentalHealthApp.Models;
using MentalHealthApp.Services;
using System.Collections.ObjectModel;
using Trigger = MentalHealthApp.Models.Trigger;
using Contact = MentalHealthApp.Models.Contact;

namespace MentalHealthApp.Views;

public partial class CrisisPlanPage : ContentPage
{
    private readonly CrisisPlanDatabaseService _databaseService;

    private readonly ObservableCollection<Trigger> _triggers = new();
    private readonly ObservableCollection<Strategy> _strategies = new();
    private readonly ObservableCollection<Contact> _contacts = new();

    public CrisisPlanPage(CrisisPlanDatabaseService databaseService)
    {
        InitializeComponent();

        _databaseService = databaseService;

        BindableLayout.SetItemsSource(TriggersCollectionView, _triggers);
        BindableLayout.SetItemsSource(StrategiesCollectionView, _strategies);
        BindableLayout.SetItemsSource(ContactsCollectionView, _contacts);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadTriggers();
        LoadStrategies();
        LoadContacts();
    }

    private void TriggersTabClicked(object sender, EventArgs e)
    {
        TriggersSection.IsVisible = true;
        StrategiesSection.IsVisible = false;
        ContactsSection.IsVisible = false;
        TriggersButton.TextColor = Color.FromArgb("#4A90E2");
        StrategiesButton.TextColor = Colors.Gray;
        ContactsButton.TextColor = Colors.Gray;
        TriggersLine.Color = Color.FromArgb("#4A90E2");
        StrategiesLine.Color = Colors.Transparent;
        ContactsLine.Color = Colors.Transparent;
    }
    private void StrategiesTabClicked(object sender, EventArgs e)
    {
        TriggersSection.IsVisible = false;
        StrategiesSection.IsVisible = true;
        ContactsSection.IsVisible = false;
        TriggersButton.TextColor = Colors.Gray;
        StrategiesButton.TextColor = Color.FromArgb("#4A90E2");
        ContactsButton.TextColor = Colors.Gray;
        TriggersLine.Color = Colors.Transparent;
        StrategiesLine.Color = Color.FromArgb("#4A90E2");
        ContactsLine.Color = Colors.Transparent;
    }
    private void ContactsTabClicked(object sender, EventArgs e)
    {
        TriggersSection.IsVisible = false;
        StrategiesSection.IsVisible = false;
        ContactsSection.IsVisible = true;
        TriggersButton.TextColor = Colors.Gray;
        StrategiesButton.TextColor = Colors.Gray;
        ContactsButton.TextColor = Color.FromArgb("#4A90E2");
        TriggersLine.Color = Colors.Transparent;
        StrategiesLine.Color = Colors.Transparent;
        ContactsLine.Color = Color.FromArgb("#4A90E2");
    }

    // ===== Triggers CRUD =====

    private async void LoadTriggers()
    {
        _triggers.Clear();
        var triggers = await _databaseService.GetTriggers();
        foreach (var t in triggers)
        {
            _triggers.Add(t);
        }
    }

    private async void AddTriggerClicked(object sender, EventArgs e)
    {
        string result = await DisplayPromptAsync("Add Trigger", "Enter a trigger:");
        if (!string.IsNullOrWhiteSpace(result))
        {
            await _databaseService.AddTrigger(new Trigger { Text = result.Trim() });
            LoadTriggers();
        }
    }

    private async void EditTriggerClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not Trigger item) return;

        string result = await DisplayPromptAsync("Edit Trigger", "Update trigger:", initialValue: item.Text);
        if (!string.IsNullOrWhiteSpace(result))
        {
            item.Text = result.Trim();
            await _databaseService.UpdateTrigger(item);
            LoadTriggers();
        }
    }

    private async void DeleteTriggerClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not Trigger item) return;

        bool confirm = await DisplayAlert("Delete Trigger", $"Remove \"{item.Text}\"?", "Delete", "Cancel");
        if (confirm)
        {
            await _databaseService.DeleteTrigger(item);
            LoadTriggers();
        }
    }

    // ===== Strategies CRUD =====

    private async void LoadStrategies()
    {
        _strategies.Clear();
        var strategies = await _databaseService.GetStrategies();
        foreach (var s in strategies)
        {
            _strategies.Add(s);
        }
    }

    private async void AddStrategyClicked(object sender, EventArgs e)
    {
        string result = await DisplayPromptAsync("Add Strategy", "Enter a strategy:");
        if (!string.IsNullOrWhiteSpace(result))
        {
            await _databaseService.AddStrategy(new Strategy { Text = result.Trim() });
            LoadStrategies();
        }
    }

    private async void EditStrategyClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not Strategy item) return;

        string result = await DisplayPromptAsync("Edit Strategy", "Update strategy:", initialValue: item.Text);
        if (!string.IsNullOrWhiteSpace(result))
        {
            item.Text = result.Trim();
            await _databaseService.UpdateStrategy(item);
            LoadStrategies();
        }
    }

    private async void DeleteStrategyClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not Strategy item) return;

        bool confirm = await DisplayAlert("Delete Strategy", $"Remove \"{item.Text}\"?", "Delete", "Cancel");
        if (confirm)
        {
            await _databaseService.DeleteStrategy(item);
            LoadStrategies();
        }
    }

    // ===== Contacts CRUD =====

    private async void LoadContacts()
    {
        _contacts.Clear();
        var contacts = await _databaseService.GetContacts();
        foreach (var c in contacts)
        {
            _contacts.Add(c);
        }
    }

    private async void AddContactClicked(object sender, EventArgs e)
    {
        string name = await DisplayPromptAsync("Add Contact", "Contact name:");
        if (string.IsNullOrWhiteSpace(name)) return;

        string phone = string.Empty;
        while (true)
        {
            phone = await DisplayPromptAsync("Add Contact", "Phone number (exactly 12 characters):", keyboard: Keyboard.Telephone, initialValue: phone);
            if (phone == null) return; // user cancelled
            phone = phone.Trim();
            if (phone.Length == 11)
            {
                break;
            }
            await DisplayAlert("Invalid Phone Number", "Phone number must be exactly 11 characters long.", "OK");
        }

        await _databaseService.AddContact(new Contact { Name = name.Trim(), Phone = phone });
        LoadContacts();
    }

    private async void EditContactClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not Contact item) return;

        string name = await DisplayPromptAsync("Edit Contact", "Contact name:", initialValue: item.Name);
        if (string.IsNullOrWhiteSpace(name)) return;

        string phone = item.Phone;
        while (true)
        {
            phone = await DisplayPromptAsync("Edit Contact", "Phone number (exactly 11 characters):", initialValue: phone, keyboard: Keyboard.Telephone);
            if (phone == null) return; // user cancelled
            phone = phone.Trim();
            if (phone.Length == 11)
            {
                break;
            }
            await DisplayAlert("Invalid Phone Number", "Phone number must be exactly 11 characters long.", "OK");
        }

        item.Name = name.Trim();
        item.Phone = phone;
        await _databaseService.UpdateContact(item);
        LoadContacts();
    }

    private async void DeleteContactClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not Contact item) return;

        bool confirm = await DisplayAlert("Delete Contact", $"Remove \"{item.Name}\"?", "Delete", "Cancel");
        if (confirm)
        {
            await _databaseService.DeleteContact(item);
            LoadContacts();
        }
    }

    private async void CallContactClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not Contact item) return;

        try
        {
            if (PhoneDialer.Default.IsSupported)
            {
                PhoneDialer.Default.Open(item.Phone);
            }
            else
            {
                await DisplayAlert("Not Supported", "Phone dialing isn't supported on this device.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Could not place call: {ex.Message}", "OK");
        }
    }
}