namespace MentalHealthApp.Converters;

/// <summary>
/// Returns true if the bound string is non-null and non-empty; false otherwise.
/// Used to show/hide elements that depend on whether a string has content.
/// </summary>
public class StringNotEmptyConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        => !string.IsNullOrWhiteSpace(value as string);

    public object? ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        => throw new NotImplementedException();
}
