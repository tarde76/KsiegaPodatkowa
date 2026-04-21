using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace KsiegaPodatkowa.WPF.Converters;

public class NegatableBooleanToVisibilityConverter : IValueConverter
{
    public bool IsNegated { get; set; } = false;
    public Visibility FalseVisibility { get; set; } = Visibility.Collapsed;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var result = bool.TryParse(value?.ToString(), out var boolValue);
        if (!result) return value ?? false;

        return boolValue switch
        {
            true when !IsNegated => Visibility.Visible,
            false when IsNegated => Visibility.Visible,
            _ => FalseVisibility
        };

    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
