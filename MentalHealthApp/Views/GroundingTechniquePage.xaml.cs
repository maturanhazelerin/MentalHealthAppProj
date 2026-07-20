namespace MentalHealthApp.Views;

public partial class GroundingTechniquePage : ContentPage
{
    // ── 5-4-3-2-1 step definitions ─────────────────────────────────────────────
    private record Step(string Emoji, string Count, string Prompt, string Hint, int Required);

    private static readonly Step[] Steps =
    {
        new("👀", "5 things you can", "SEE",
            "Look around — a colour, an object, a shadow...", 5),
        new("🤚", "4 things you can", "TOUCH",
            "Notice textures near you — your clothes, a surface, the air...", 4),
        new("👂", "3 things you can", "HEAR",
            "Listen closely — traffic, your breath, a fan humming...", 3),
        new("👃", "2 things you can", "SMELL",
            "Take a slow breath — coffee, fresh air, your surroundings...", 2),
        new("👅", "1 thing you can", "TASTE",
            "Any taste in your mouth right now?", 1),
    };

    private static readonly string[] PositiveFeedback =
    {
        "Nice one!", "Good!", "Keep going!", "Great awareness!", "You got this!"
    };

    private int    _stepIndex;
    private int    _answersGiven;
    private Random _rng = new();

    // ── Lifecycle ──────────────────────────────────────────────────────────────

    public GroundingTechniquePage()
    {
        InitializeComponent();
        ShowIntro();
    }

    // ── Navigation helpers ─────────────────────────────────────────────────────

    private void ShowIntro()
    {
        IntroFrame.IsVisible    = true;
        StepFrame.IsVisible     = false;
        CompleteFrame.IsVisible = false;
    }

    private void ShowStep(int index)
    {
        IntroFrame.IsVisible    = false;
        StepFrame.IsVisible     = true;
        CompleteFrame.IsVisible = false;

        _stepIndex    = index;
        _answersGiven = 0;

        var step = Steps[index];

        StepEmoji.Text       = step.Emoji;
        StepCountLabel.Text  = step.Count;
        StepPrompt.Text      = step.Prompt;
        StepHint.Text        = step.Hint;

        // Build progress dots
        ProgressDots.Children.Clear();
        for (int i = 0; i < Steps.Length; i++)
        {
            ProgressDots.Children.Add(new BoxView
            {
                WidthRequest    = 10,
                HeightRequest   = 10,
                CornerRadius    = 5,
                BackgroundColor = i == index ? Color.FromArgb("#4A90E2") : Color.FromArgb("#D6E8FF"),
                VerticalOptions = LayoutOptions.Center
            });
        }

        // Build empty answer slots
        AnswerSlots.Children.Clear();
        for (int i = 0; i < step.Required; i++)
        {
            AnswerSlots.Children.Add(new Label
            {
                Text      = $"{i + 1}. ___",
                TextColor = Color.FromArgb("#AAAAAA"),
                FontSize  = 15
            });
        }

        AnswerEntry.Text      = string.Empty;
        AnswerEntry.IsEnabled = true;   // re-enable in case previous step disabled it
        FeedbackLabel.IsVisible = false;
        NextBtn.IsEnabled       = false;
        // Small delay so the layout is ready before requesting focus
        Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(150), () => AnswerEntry.Focus());
    }

    private void ShowComplete()
    {
        IntroFrame.IsVisible    = false;
        StepFrame.IsVisible     = false;
        CompleteFrame.IsVisible = true;
    }

    // ── Answer logic ───────────────────────────────────────────────────────────

    private void RecordAnswer()
    {
        var text = AnswerEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(text)) return;

        var step = Steps[_stepIndex];
        if (_answersGiven >= step.Required) return;

        // Fill the corresponding slot
        var slot = (Label)AnswerSlots.Children[_answersGiven];
        slot.Text      = $"{_answersGiven + 1}. {text}";
        slot.TextColor = Color.FromArgb("#1A1A2E");

        _answersGiven++;
        AnswerEntry.Text = string.Empty;

        // Positive feedback
        FeedbackLabel.Text      = PositiveFeedback[_rng.Next(PositiveFeedback.Length)];
        FeedbackLabel.IsVisible = true;

        if (_answersGiven >= step.Required)
        {
            FeedbackLabel.Text    = $"All {step.Required} found! Tap Next.";
            NextBtn.IsEnabled     = true;
            AnswerEntry.IsEnabled = false;   // all slots filled; disable until next step
        }
        else
        {
            int remaining = step.Required - _answersGiven;
            FeedbackLabel.Text = $"{remaining} more to go...";
            // Keep the keyboard open so the user can immediately type the next item
            Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(50), () => AnswerEntry.Focus());
        }
    }

    // ── Event handlers ─────────────────────────────────────────────────────────

    private void OnStartClicked(object sender, EventArgs e) => ShowStep(0);

    private void OnAddAnswerClicked(object sender, EventArgs e) => RecordAnswer();

    private void OnEntryCompleted(object sender, EventArgs e) => RecordAnswer();

    private void OnSkipClicked(object sender, EventArgs e) => Advance();

    private void OnNextClicked(object sender, EventArgs e) => Advance();

    private void Advance()
    {
        int next = _stepIndex + 1;
        if (next < Steps.Length)
            ShowStep(next);
        else
            ShowComplete();
    }

    private void OnRestartClicked(object sender, EventArgs e) => ShowIntro();
}
