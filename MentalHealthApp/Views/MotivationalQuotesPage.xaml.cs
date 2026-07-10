namespace MentalHealthApp.Views;

public partial class MotivationalQuotesPage : ContentPage
{
    private readonly string[] quotes =
    {
        "Every day is a fresh start.",

        "You are stronger than you think.",

        "Progress, not perfection.",

        "It's okay to take a break.",

        "Small steps every day lead to big changes.",

        "Your feelings are valid.",

        "Difficult roads often lead to beautiful destinations.",

        "Believe in yourself—you've overcome hard days before."
    };

    private readonly Random random = new();

    public MotivationalQuotesPage()
    {
        InitializeComponent();
        ShowRandomQuote();
    }

    private void NewQuoteClicked(object sender, EventArgs e)
    {
        ShowRandomQuote();
    }

    private void ShowRandomQuote()
    {
        QuoteLabel.Text = quotes[random.Next(quotes.Length)];
    }
}