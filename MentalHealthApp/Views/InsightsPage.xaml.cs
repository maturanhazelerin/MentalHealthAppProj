using MentalHealthApp.ViewModels;

namespace MentalHealthApp.Views;

public partial class InsightsPage : ContentPage
{
    private readonly InsightsViewModel _viewModel;

    public InsightsPage(InsightsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel     = viewModel;
        BindingContext = _viewModel;

        // Redraw chart when data changes; update button highlight when filter changes
        _viewModel.PropertyChanged += (s, e) =>
        {
            switch (e.PropertyName)
            {
                case nameof(InsightsViewModel.MoodStats):
                    RefreshPieChart();
                    break;
                case nameof(InsightsViewModel.IsThreeDaysActive):
                case nameof(InsightsViewModel.IsSevenDaysActive):
                case nameof(InsightsViewModel.IsThirtyDaysActive):
                    UpdateFilterButtonStyles();
                    break;
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync();
        RefreshPieChart();
        UpdateFilterButtonStyles();
    }

    /// <summary>
    /// Rebuilds the MoodPieDrawable from current MoodStats and invalidates the GraphicsView.
    /// </summary>
    private void RefreshPieChart()
    {
        PieChart.Drawable = new MoodPieDrawable
        {
            Slices = _viewModel.MoodStats
                .Select(s => (s.Emoji, s.Label, s.BarColor, s.Percentage))
                .ToList()
        };
        PieChart.Invalidate();
    }

    /// <summary>
    /// Updates filter button appearance to reflect the currently selected range.
    /// Called both on page appear and whenever an IsXxxDaysActive flag changes.
    /// </summary>
    private void UpdateFilterButtonStyles()
    {
        var activeColor   = Color.FromArgb("#4A90E2");
        var inactiveColor = Color.FromArgb("#EAF3FF");
        var activeText    = Colors.White;
        var inactiveText  = Color.FromArgb("#4A90E2");

        Btn3Days.BackgroundColor  = _viewModel.IsThreeDaysActive  ? activeColor : inactiveColor;
        Btn3Days.TextColor        = _viewModel.IsThreeDaysActive  ? activeText  : inactiveText;

        Btn7Days.BackgroundColor  = _viewModel.IsSevenDaysActive  ? activeColor : inactiveColor;
        Btn7Days.TextColor        = _viewModel.IsSevenDaysActive  ? activeText  : inactiveText;

        Btn30Days.BackgroundColor = _viewModel.IsThirtyDaysActive ? activeColor : inactiveColor;
        Btn30Days.TextColor       = _viewModel.IsThirtyDaysActive ? activeText  : inactiveText;
    }
}