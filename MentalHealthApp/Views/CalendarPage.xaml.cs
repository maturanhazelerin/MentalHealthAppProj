using MentalHealthApp.ViewModels;

namespace MentalHealthApp.Views;

public partial class CalendarPage : ContentPage
{
    private readonly CalendarViewModel _viewModel;

    // Track the last selected button so we can deselect it on the next tap
    private Button? _lastSelectedButton;
    // Track today's button separately so we can restore its blue highlight on deselect
    private Button? _todayButton;

    public CalendarPage(CalendarViewModel viewModel)
    {
        InitializeComponent();
        _viewModel     = viewModel;
        BindingContext = _viewModel;

        // Regenerate the calendar grid whenever the user navigates to a different month
        _viewModel.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(CalendarViewModel.CurrentDisplayMonth))
            {
                _lastSelectedButton = null;
                _todayButton        = null;
                GenerateMonthCalendar();
            }
        };
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Generate only once; re-generation is driven by PropertyChanged above
        if (MonthContainer.Children.Count == 0)
            GenerateMonthCalendar();
    }

    /// <summary>
    /// Clears MonthContainer and builds the calendar grid for CurrentDisplayMonth.
    /// Defaults to (and highlights) the current real-world date.
    /// </summary>
    private void GenerateMonthCalendar()
    {
        MonthContainer.Children.Clear();

        DateTime displayMonth = _viewModel.CurrentDisplayMonth;
        DateTime today        = DateTime.Today;

        // ── Day-of-week header row ──────────────────────────────────────
        Grid headerGrid = new Grid { ColumnSpacing = 4 };
        for (int i = 0; i < 7; i++)
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition());

        string[] dayNames = { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
        for (int i = 0; i < 7; i++)
        {
            headerGrid.Add(new Label
            {
                Text              = dayNames[i],
                FontAttributes    = FontAttributes.Bold,
                FontSize          = 12,
                TextColor         = Colors.Black,
                HorizontalOptions = LayoutOptions.Center
            }, i, 0);
        }
        MonthContainer.Children.Add(headerGrid);

        // ── Date buttons ────────────────────────────────────────────────
        Grid daysGrid = new Grid { ColumnSpacing = 4, RowSpacing = 4 };
        for (int i = 0; i < 7; i++)
            daysGrid.ColumnDefinitions.Add(new ColumnDefinition());
        for (int i = 0; i < 6; i++)
            daysGrid.RowDefinitions.Add(new RowDefinition { Height = 44 });

        DateTime firstOfMonth = new DateTime(displayMonth.Year, displayMonth.Month, 1);
        int startCol  = (int)firstOfMonth.DayOfWeek;
        int totalDays = DateTime.DaysInMonth(displayMonth.Year, displayMonth.Month);

        int row = 0, col = startCol;

        // Is today visible in this month?
        bool todayIsThisMonth = today.Year == displayMonth.Year &&
                                today.Month == displayMonth.Month;

        // Is the currently selected date (if any) in this month?
        bool selectedIsThisMonth = _viewModel.HasDateSelected &&
                                   _viewModel.SelectedDate.Year  == displayMonth.Year &&
                                   _viewModel.SelectedDate.Month == displayMonth.Month;

        for (int day = 1; day <= totalDays; day++)
        {
            DateTime date       = new DateTime(displayMonth.Year, displayMonth.Month, day);
            bool     isToday    = todayIsThisMonth    && day == today.Day;
            bool     isSelected = selectedIsThisMonth && day == _viewModel.SelectedDate.Day;

            Color bgColor  = Colors.Transparent;
            Color txtColor = Colors.Black;

            if (isToday)                   { bgColor = Color.FromArgb("#4A90E2"); txtColor = Colors.White; }
            if (isSelected && !isToday)    { bgColor = Color.FromArgb("#2E6DC4"); txtColor = Colors.White; }
            if (!isToday && !isSelected)   { bgColor = Color.FromArgb("#EAF3FF"); txtColor = Colors.Black; }

            Button btn = new Button
            {
                Text            = day.ToString(),
                BackgroundColor = bgColor,
                TextColor       = txtColor,
                CornerRadius    = 10,
                FontSize        = 13,
                Padding         = new Thickness(0),
                Margin          = new Thickness(0)
            };

            if (isToday)    _todayButton        = btn;
            if (isSelected) _lastSelectedButton = btn;

            // Capture for the closure
            DateTime capturedDate    = date;
            bool     capturedIsToday = isToday;
            Button   capturedBtn     = btn;

            btn.Clicked += async (_, _) =>
            {
                // Deselect previous button, preserving today's blue if needed
                if (_lastSelectedButton != null && _lastSelectedButton != capturedBtn)
                {
                    if (_lastSelectedButton == _todayButton)
                    {
                        _lastSelectedButton.BackgroundColor = Color.FromArgb("#4A90E2");
                        _lastSelectedButton.TextColor       = Colors.White;
                    }
                    else
                    {
                        _lastSelectedButton.BackgroundColor = Color.FromArgb("#EAF3FF");
                        _lastSelectedButton.TextColor       = Colors.Black;
                    }
                }

                // Highlight newly selected button (keep today's colour if it IS today)
                if (!capturedIsToday)
                {
                    capturedBtn.BackgroundColor = Color.FromArgb("#2E6DC4");
                    capturedBtn.TextColor       = Colors.White;
                }
                _lastSelectedButton = capturedBtn;

                // Fetch mood data from ViewModel
                await _viewModel.DayClickedCommand.ExecuteAsync(capturedDate);

                // Scroll back to top so user sees the info panel
                await MainScrollView.ScrollToAsync(0, 0, true);
            };

            daysGrid.Add(btn, col, row);
            col++;
            if (col > 6) { col = 0; row++; }
        }

        MonthContainer.Children.Add(daysGrid);
    }
}
