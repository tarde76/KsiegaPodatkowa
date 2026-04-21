using Microsoft.Xaml.Behaviors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace KsiegaPodatkowa.WPF.Behaviors;

public class MoveToNextWizardPageBehavior : Behavior<Frame>
{
    public static void SetMoveToNextWizardPage(DependencyObject moveToNextWizardPropertyProperty, bool value)
        => moveToNextWizardPropertyProperty.SetValue(MoveToNextWizardPropertyProperty, value);

    public static bool GetMoveToNextWizardPage(DependencyObject moveToNextWizardPropertyProperty)
        => (bool)moveToNextWizardPropertyProperty.GetValue(MoveToNextWizardPropertyProperty);

    // Using a DependencyProperty as the backing store for MoveToNextWizardProperty.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty MoveToNextWizardPropertyProperty =
        DependencyProperty.Register(name: "MoveToNextWizardPage", 
                                    propertyType: typeof(bool), 
                                    ownerType: typeof(MoveToNextWizardPageBehavior), 
                                    typeMetadata: new PropertyMetadata(defaultValue: false, OnMoveToNextWizardPageChanged));

    private static void OnMoveToNextWizardPageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is not bool newValue || !newValue)
            return;

        var behavior = d as MoveToNextWizardPageBehavior;

        if (behavior?.AssociatedObject is Frame frame)
        {
            //var nextPage = e.NewValue as Page;

            //if (nextPage is null) closeWizard(); // check if passing null means to close the wizard

            //frame.Navigate(nextPage);

            throw new NotImplementedException("Navigation to the next wizard page is not implemented yet.");
        }
    }
}
