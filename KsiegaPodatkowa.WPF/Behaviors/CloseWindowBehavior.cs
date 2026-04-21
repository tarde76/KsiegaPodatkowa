using Microsoft.Xaml.Behaviors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace KsiegaPodatkowa.WPF.Behaviors;

public static class CloseWindowBehavior
{
    public static readonly System.Windows.DependencyProperty CloseWindowProperty =
        DependencyProperty.RegisterAttached(
            name: "CloseWindow",
            propertyType: typeof(bool?),
            ownerType: typeof(CloseWindowBehavior),
            defaultMetadata: new UIPropertyMetadata(defaultValue: false, 
                                                    propertyChangedCallback: OnCloseWindowChanged));

    public static void SetCloseWindow(DependencyObject d, bool? value) =>
        d.SetValue(CloseWindowProperty, value);

    public static bool? GetCloseWindow(DependencyObject d) =>
        (bool?)d.GetValue(CloseWindowProperty);

    private static void OnCloseWindowChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if ((bool?)e.NewValue is null) return;

        if (d is Control control)
        {
            DependencyObject parent = control;

            while (parent is not null && parent is not Window)
            {
                parent = VisualTreeHelper.GetParent(parent);
            }

            ArgumentNullException.ThrowIfNull(parent);

            if (parent is Window window)
            {
                window.DialogResult = (bool)e.NewValue;
            }
        }

    }
}
