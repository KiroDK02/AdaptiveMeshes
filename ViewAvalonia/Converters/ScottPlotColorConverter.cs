using System;
using System.Globalization;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace ViewAvalonia.Converters;

public class ScottPlotColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is ScottPlot.Color color
            ? Color.FromArgb(color.A, color.R, color.G, color.B)
            : BindingOperations.DoNothing;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is Color color
            ? new ScottPlot.Color(color.R, color.G, color.B, color.A)
            : BindingOperations.DoNothing;
}
