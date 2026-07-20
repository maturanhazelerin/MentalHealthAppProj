using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace MentalHealthApp.Views;

public partial class MotivationalQuotesPage : ContentPage
{
    private static readonly HttpClient _http = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(10)
    };

    // Fallback quotes used when the API is unreachable
    private static readonly string[] _fallback =
    {
        "Every day is a fresh start.",
        "You are stronger than you think.",
        "Progress, not perfection.",
        "It is okay to take a break.",
        "Small steps every day lead to big changes.",
        "Your feelings are valid.",
        "Difficult roads often lead to beautiful destinations.",
        "Believe in yourself. You have overcome hard days before."
    };

    private static readonly Random _random = new();

    public MotivationalQuotesPage()
    {
        InitializeComponent();
        _ = LoadQuoteAsync();
    }

    private void NewQuoteClicked(object sender, EventArgs e)
    {
        _ = LoadQuoteAsync();
    }

    private async Task LoadQuoteAsync()
    {
        QuoteLabel.Text = "Fetching a quote...";

        try
        {
            // ZenQuotes returns an array: [{ "q": "...", "a": "..." }]
            var quotes = await _http.GetFromJsonAsync<ZenQuote[]>(
                "https://zenquotes.io/api/random");

            if (quotes is { Length: > 0 } && !string.IsNullOrWhiteSpace(quotes[0].Q))
                QuoteLabel.Text = $"\"{quotes[0].Q}\"\n\n- {quotes[0].A}";
            else
                ShowFallback();
        }
        catch
        {
            ShowFallback();
        }
    }

    private void ShowFallback()
    {
        QuoteLabel.Text = _fallback[_random.Next(_fallback.Length)];
    }

    // Minimal DTO for ZenQuotes JSON
    private sealed class ZenQuote
    {
        [JsonPropertyName("q")] public string Q { get; set; } = string.Empty;
        [JsonPropertyName("a")] public string A { get; set; } = string.Empty;
    }
}
