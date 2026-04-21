using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Linq;
using System.Windows.Controls.Primitives;
using KsiegaPodatkowa.WPF.Contracts;

namespace KsiegaPodatkowa.WPF.CommonViews;

/// <summary>
/// Interaction logic for WizardContainerView.xaml
/// </summary>
public partial class WizardContainerView : Window
{
    private readonly IWizardConfiguration _wizardConfiguration;

    public WizardContainerView(IWizardViewModel wizardViewModel)
    {
        InitializeComponent();
        SizeChanged += CenterOnScreen;
        FrameWizardPages.NavigationService.LoadCompleted += OnPageLoaded;

        this._wizardConfiguration = wizardViewModel.PageResolverService;
        this.DataContext = wizardViewModel;
    }

    private void OnPageLoaded(object sender, NavigationEventArgs e)
    {
        if (e.Content is Page newPage) 
        { 
            newPage.DataContext = this.DataContext;
        }

        CenterOnScreen(sender, e); 
    }

    private void ButtonBack_Click(object sender, RoutedEventArgs e)
    {
        FrameWizardPages.GoBack();
    }

    private void ButtonForward_Click(object sender, RoutedEventArgs e)
    {
        FrameWizardPages.GoForward();
    }
    private void ButtonClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
    private void BackHistoryMenu_Opened(object sender, RoutedEventArgs e)
    {
        MenuItem? menu = sender as MenuItem;
        ArgumentNullException.ThrowIfNull(menu);

        menu.Items.Clear();

        menu.Items.Add(new MenuItem() { Header = "Back History:", IsEnabled = true });

    }

    private void Window_Initialized(object sender, EventArgs e)
    {
        ((ICommand)((IWizardViewModel)DataContext).MoveToNextPage).Execute(null);
    }
    private void CenterOnScreen(object sender, EventArgs e)
    {
        WindowState = WindowState.Normal;

        Left = (SystemParameters.PrimaryScreenWidth - ActualWidth) / 2;
        Top = (SystemParameters.PrimaryScreenHeight - ActualHeight) / 2;
    }

    private void FrameWizardPages_Navigated(object sender, NavigationEventArgs e)
    {
        var frame = sender as Frame;
        IWizardViewModel viewModel = DataContext as IWizardViewModel
                                    ?? throw new InvalidOperationException("DataContext is not of type IWizardViewModel");

        if (viewModel.NavigationButtonsVisible)
        {
            ButtonBack.Visibility = frame?.NavigationService.CanGoBack switch
            {
                true => Visibility.Visible,
                false or null => Visibility.Hidden
            };

            ButtonForward.Visibility = frame?.NavigationService.CanGoForward switch
            {
                true => Visibility.Visible,
                false or null => Visibility.Hidden
            };

            ButtonDropDown.Visibility = ButtonBack.Visibility == Visibility.Visible || ButtonForward.Visibility == Visibility.Visible
                                      ? Visibility.Visible
                                      : Visibility.Hidden;
        }

        // CurrentPage dependency property must be upadated for ViewModel to know about navigation changes

        Page? currentPage = e.Content as Page;

        viewModel.CurrentPage = currentPage?.Tag as string;
    }


    private void ButtonDropDown_Checked(object sender, RoutedEventArgs e)
    {
        PopulateHistoryDropDown();

        // Toggle popup explicitly in preview handler so the Popup doesn't auto-close

        PopupNavigationHistory.IsOpen = true;

        // Prevent further processing (Popup's internal mouse handling) so StaysOpen behavior won't interfere
        e.Handled = true;
    }

    private void PopulateHistoryDropDown()
    {
        var backHistory = FrameWizardPages.BackStack
            ?.OfType<JournalEntry>()
            .Reverse()
            .Select(entry => CreateButtonOfJournalEntry(entry, "←", HorizontalAlignment.Left))
            ?? Enumerable.Empty<Button>();
        var forwardHistory = FrameWizardPages.ForwardStack
            ?.OfType<JournalEntry>()
            .Select(entry => CreateButtonOfJournalEntry(entry, "→", HorizontalAlignment.Left))
            ?? Enumerable.Empty<Button>();
        var currentPage =
            CreateButtonOfJournalEntry(null, "", HorizontalAlignment.Center);

        var historyItems =
            backHistory
            .Append(currentPage)
            .Concat(forwardHistory);

        ListNavigationHistory.Items.Clear();

        foreach (var item in historyItems)
        {
            ListNavigationHistory.Items.Add(item);
        }

        Button CreateButtonOfJournalEntry(JournalEntry? entry, string arrow, HorizontalAlignment alignment)
        {
            var button = new Button()
            {
                Content = entry is not null ? $"{arrow} {entry?.Name}" : "Current Page",
                Tag = entry,
                HorizontalContentAlignment = alignment,
                Padding = new Thickness(10, 5, 10, 5),
                Background = System.Windows.Media.Brushes.Transparent,
                BorderBrush = System.Windows.Media.Brushes.LightGray
            };
            button.Click += HistoryItemButton_Click;

            if (entry is null)
                button.SetResourceReference(BackgroundProperty, System.Windows.SystemColors.GradientActiveCaptionBrushKey);

            return button;
        }
    }

    private void HistoryItemButton_Click(object s, RoutedEventArgs e)
    {
        if (s is not Button btn) return;

        var targetEntry = btn.Tag as JournalEntry;

        if (targetEntry is not null)
        {
            // Navigate back or forward to the selected entry

            if (backStack().Contains(targetEntry))
            {
                while (FrameWizardPages.CanGoBack && backStack().FirstOrDefault() != targetEntry)
                {
                    FrameWizardPages.GoBack();
                }
                if (FrameWizardPages.CanGoBack && backStack().FirstOrDefault() == targetEntry)
                {
                    FrameWizardPages.GoBack();
                }
            }
            else
            {
                while (FrameWizardPages.CanGoForward && forwardStack().FirstOrDefault() != targetEntry)
                {
                    FrameWizardPages.GoForward();
                }
                if (FrameWizardPages.CanGoForward && forwardStack().FirstOrDefault() == targetEntry)
                {
                    FrameWizardPages.GoForward();
                }
            }
        }

        PopupNavigationHistory.IsOpen = false;

        IEnumerable<JournalEntry> backStack() => FrameWizardPages.BackStack?.OfType<JournalEntry>() ?? Enumerable.Empty<JournalEntry>() ?? Enumerable.Empty<JournalEntry>();
        IEnumerable<JournalEntry> forwardStack() => FrameWizardPages.ForwardStack?.OfType<JournalEntry>() ?? Enumerable.Empty<JournalEntry>() ?? Enumerable.Empty<JournalEntry>();
    }

    private void ButtonDropDown_Unchecked(object sender, RoutedEventArgs e)
    {
        PopupNavigationHistory.IsOpen = false;
    }

    private void PopupNavigationHistory_Closed(object sender, EventArgs e)
    {
        ButtonDropDown.IsChecked = false;
    }

    private void PopupNavigationHistory_Opened(object sender, EventArgs e)
    {
        PopulateHistoryDropDown();
    }

    private void Header_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left)
        {
            this.DragMove();
        }
    }
}
