using Microsoft.Xaml.Behaviors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace KsiegaPodatkowa.WPF.Behaviors;

class MoveToPreviousWizardPageBehavior : Behavior<Frame>
{
    public static void SetMoveToPreviousWizardPage(DependencyObject moveToPrevWizardPropertyProperty, bool value)
    => moveToPrevWizardPropertyProperty.SetValue(MoveToPreviousWizardPropertyProperty, value);

    public static bool GetMoveToPreviousWizardPage(DependencyObject moveToPrevWizardPropertyProperty)
        => (bool)moveToPrevWizardPropertyProperty.GetValue(MoveToPreviousWizardPropertyProperty);

    // Using a DependencyProperty as the backing store for MoveToNextWizardProperty.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty MoveToPreviousWizardPropertyProperty =
        DependencyProperty.Register(name: "MoveToPreviousWizardPage",
                                    propertyType: typeof(bool),
                                    ownerType: typeof(MoveToPreviousWizardPageBehavior),
                                    typeMetadata: new PropertyMetadata(defaultValue: false, OnMoveToPreviousWizardPageChanged));

    private static void OnMoveToPreviousWizardPageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is not bool || !(bool)e.NewValue)
            return;

        var behavior = d as MoveToPreviousWizardPageBehavior;

        if (behavior?.AssociatedObject is Frame frame)
        {
            //var nextPage = e.NewValue as Page;

            //if (nextPage is null) closeWizard(); // check if passing null means to close the wizard

            frame.NavigationService.GoBack();

            SetMoveToPreviousWizardPage(d, false);
        }
    }
}
