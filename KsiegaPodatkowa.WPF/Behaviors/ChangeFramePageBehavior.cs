using KsiegaPodatkowa.WPF.Contracts;
using Microsoft.Xaml.Behaviors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace KsiegaPodatkowa.WPF.Behaviors;

public class ChangeFramePageBehavior : Behavior<Frame>
{
    public static void SetCurrentPage(DependencyObject d, string? value)
        => d.SetValue(CurrentPageProperty, value);
    
    public static string? GetCurrentPage(DependencyObject d)
        => (string?)d.GetValue(CurrentPageProperty);

    public static readonly DependencyProperty CurrentPageProperty =
        DependencyProperty.Register(
            name: "CurrentPage",
            propertyType: typeof(string),
            ownerType: typeof(ChangeFramePageBehavior),
            typeMetadata: new PropertyMetadata(defaultValue: null, propertyChangedCallback: OnCurrentPageChanged));

    public static void SetPageResolver(DependencyObject d, Func<string, Page> value)
        => d.SetValue(PageResolverProperty, value);

    public static IWizardConfiguration GetPageResolver(DependencyObject d) 
        => (IWizardConfiguration)d.GetValue(PageResolverProperty);

    public static readonly DependencyProperty PageResolverProperty =
        DependencyProperty.Register(
            name: "PageResolver",
            propertyType: typeof(IWizardConfiguration),
            ownerType: typeof(ChangeFramePageBehavior),
            typeMetadata: new PropertyMetadata(defaultValue: null));

    private static void OnCurrentPageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var behavior = d as ChangeFramePageBehavior;

        if (behavior?.AssociatedObject is Frame frame)
            switch (e.NewValue)
            {
                case string:
                    MoveToNextPage(d, e, frame);
                    break;
                case null:
                    CloseWizard(behavior);
                    break;
            }
    }

    private static void MoveToNextPage(DependencyObject d, DependencyPropertyChangedEventArgs e, Frame frame)
    {
        var pageResolver = GetPageResolver(d);
        ArgumentNullException.ThrowIfNull(pageResolver, "Page resolver cannot be null.");

        Page? newPage = e.NewValue is null
                      ? null
                      : pageResolver.GetPageByKey((string)e.NewValue);

        newPage?.DataContext = frame.DataContext;
        newPage?.Tag = e.NewValue as string;

        frame.Navigate(newPage);
    }

    private static void CloseWizard(ChangeFramePageBehavior? behavior)
    {
        if (behavior is null || behavior.AssociatedObject is null)
            return;

        // Try Window.GetWindow first (preferred).
        var window = Window.GetWindow(behavior.AssociatedObject);

        // Fallback: walk the visual tree to find a Window ancestor.
        if (window is null)
        {
            DependencyObject? parent = behavior.AssociatedObject;
            while (parent is not null && parent is not Window)
            {
                parent = VisualTreeHelper.GetParent(parent);
            }
            window = parent as Window;
        }

        // Close the window if found.
        window?.Close();
    }
}
