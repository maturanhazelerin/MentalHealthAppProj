namespace MentalHealthApp.Views;

public partial class CalendarPage : ContentPage
{
    public CalendarPage()
    {
        InitializeComponent();
        GenerateYearCalendar();
    }


    private void GenerateYearCalendar()
    {
        int year = 2026;

        for (int month = 1; month <= 12; month++)
        {
            DateTime currentMonth = new DateTime(year, month, 1);

            Label monthTitle = new Label
            {
                Text = currentMonth.ToString("MMMM"),
                FontSize = 22,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#4A90E2")
            };


            YearCalendar.Children.Add(monthTitle);


            Grid calendarGrid = new Grid
            {
                ColumnSpacing = 5,
                RowSpacing = 5
            };


            // 7 columns for days
            for (int i = 0; i < 7; i++)
            {
                calendarGrid.ColumnDefinitions.Add(
                    new ColumnDefinition());
            }


            // 6 rows maximum
            for (int i = 0; i < 6; i++)
            {
                calendarGrid.RowDefinitions.Add(
                    new RowDefinition());
            }


            string[] days =
            {
                "Sun",
                "Mon",
                "Tue",
                "Wed",
                "Thu",
                "Fri",
                "Sat"
            };


            // Week labels
            for (int i = 0; i < 7; i++)
            {
                Label dayName = new Label
                {
                    Text = days[i],
                    FontAttributes = FontAttributes.Bold,
                    HorizontalOptions = LayoutOptions.Center
                };

                calendarGrid.Add(dayName, i, 0);
            }


            int startDay =
                (int)currentMonth.DayOfWeek;


            int totalDays =
                DateTime.DaysInMonth(year, month);


            int row = 1;
            int column = startDay;


            for (int day = 1; day <= totalDays; day++)
            {
                Button dateButton = new Button
                {
                    Text = day.ToString(),
                    BackgroundColor = Color.FromArgb("#EAF3FF"),
                    TextColor = Color.FromArgb("#4A90E2"),
                    CornerRadius = 10,
                    FontSize = 14
                };


                DateTime selectedDate =
                    new DateTime(year, month, day);


                dateButton.Clicked += (sender, e) =>
                {
                    DateClicked(selectedDate);
                };


                calendarGrid.Add(
                    dateButton,
                    column,
                    row);


                column++;


                if (column > 6)
                {
                    column = 0;
                    row++;
                }
            }


            YearCalendar.Children.Add(calendarGrid);
        }
    }



    private void DateClicked(DateTime date)
    {
        SelectedDateLabel.Text =
            date.ToString("MMMM dd, yyyy");


        // Backend will replace these later
        MoodLabel.Text = "";
        NoteLabel.Text = "";
    }
}