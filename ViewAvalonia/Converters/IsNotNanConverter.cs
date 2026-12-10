using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace ViewAvalonia.Converters;

/// <summary>
/// Аналог NanToVisibilityConverter из WPF: в Avalonia видимость задаётся bool-свойством IsVisible.
/// </summary>
public class IsNotNanConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is double d && !double.IsNaN(d);

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
